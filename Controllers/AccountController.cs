using System;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

using System.Collections.Concurrent;

namespace PruebaTecnica.Controllers
{
    public class AccountController : Controller
    {
        private readonly string _connectionString;

        public class LockoutInfo 
        {
            public int Attempts { get; set; }
            public DateTime? LockUntil { get; set; }
        }

        private static readonly ConcurrentDictionary<string, LockoutInfo> _lockouts = new ConcurrentDictionary<string, LockoutInfo>();

        public AccountController(IConfiguration configuration)
        {
            // Usando Trusted_Connection para desarrollo local en Windows, asumiendo (localdb) o SQL Server Express/Developer local
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? "Server=localhost;Database=PruebaTecnicaDB;Trusted_Connection=True;Encrypt=False;";
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var lockoutInfo = _lockouts.GetOrAdd(model.Username, new LockoutInfo());

                if (lockoutInfo.LockUntil.HasValue && lockoutInfo.LockUntil.Value > DateTime.Now)
                {
                    TempData["LockUntil"] = lockoutInfo.LockUntil.Value.ToString("o");
                    return RedirectToAction("Locked");
                }
                else if (lockoutInfo.LockUntil.HasValue && lockoutInfo.LockUntil.Value <= DateTime.Now)
                {
                    lockoutInfo.Attempts = 0;
                    lockoutInfo.LockUntil = null;
                }

                bool isValidUser = ValidateUser(model.Username, model.Password);
                
                if (isValidUser)
                {
                    lockoutInfo.Attempts = 0;
                    lockoutInfo.LockUntil = null;
                    Response.Cookies.Append("AuthUserDocument", model.Username);
                    return RedirectToAction("Profile", "User");
                }
                else
                {
                    lockoutInfo.Attempts++;
                    if (lockoutInfo.Attempts >= 5)
                    {
                        if (!lockoutInfo.LockUntil.HasValue || lockoutInfo.LockUntil.Value <= DateTime.Now)
                        {
                            lockoutInfo.LockUntil = DateTime.Now.AddMinutes(1);
                            EnviarCorreoBloqueo(model.Username);
                        }
                        TempData["LockUntil"] = lockoutInfo.LockUntil.Value.ToString("o");
                        return RedirectToAction("Locked");
                    }

                    ModelState.AddModelError("Username", "❗ Usuario incorrecto");
                    ModelState.AddModelError("Password", "❗ Contraseña incorrecta");
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Locked()
        {
            if (TempData["LockUntil"] != null)
            {
                ViewBag.LockUntil = TempData["LockUntil"];
                TempData.Keep("LockUntil");
            }
            return View();
        }

        private void EnviarCorreoBloqueo(string username)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT NombreCompleto, Correo FROM Usuarios WHERE NombreUsuario = @Username";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read() && reader["Correo"] != DBNull.Value)
                            {
                                string nombre = reader["NombreCompleto"].ToString() ?? username;
                                string correo = reader["Correo"].ToString() ?? "";

                                if(!string.IsNullOrEmpty(correo))
                                {
                                    // Simulación de envío de correo SMTP
                                    Console.WriteLine("\n==============================================");
                                    Console.WriteLine($"[SIMULACIÓN - N2] ENVIANDO CORREO DE NOTIFICACIÓN DE BLOQUEO");
                                    Console.WriteLine($"Para: {nombre} <{correo}>");
                                    Console.WriteLine($"Asunto: Cuenta bloqueada por seguridad");
                                    Console.WriteLine($"Cuerpo: Estimado(a), su cuenta en CEPLAN ha sido bloqueada temporalmente por 1 minuto tras 5 intentos fallidos.");
                                    Console.WriteLine("==============================================\n");
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error simulando correo de bloqueo: {ex.Message}");
            }
        }

        private bool ValidateUser(string username, string password)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    // Para un flujo con mejores practicas se usa hashing, aqui como prueba leemos directo de la DB creada
                    string query = "SELECT COUNT(1) FROM Usuarios WHERE NombreUsuario = @username AND Contrasena = @password";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@password", password);
                        
                        int count = (int)command.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al conectar a DB: " + ex.Message);
                // Retornar falso si la DB falla
                return false;
            }
        }
    }
}
