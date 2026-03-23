using System;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace PruebaTecnica.Controllers
{
    public class UserController : Controller
    {
        private readonly string _connectionString;

        public UserController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") 
                ?? "Server=localhost;Database=PruebaTecnicaDB;Trusted_Connection=True;Encrypt=False;";
        }

        public IActionResult Profile()
        {
            var userDoc = Request.Cookies["AuthUserDocument"];
            if (string.IsNullOrEmpty(userDoc))
            {
                return RedirectToAction("Login", "Account");
            }

            UserProfileViewModel model = new UserProfileViewModel();
            
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
                        NombreCompleto, Correo, PrimerApellido, SegundoApellido, 
                        TipoDocumento, NumeroDocumento, FechaNacimiento, Nacionalidad, 
                        Sexo, CorreoSecundario, TelefonoMovil, TelefonoSecundario, 
                        TipoContratacion, FechaContratacion, Estado, Rol, Entidad 
                        FROM Usuarios WHERE NombreUsuario = @username";
                        
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", userDoc);
                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // In the new SQL script, we can save "Nombres" directly, 
                                // but for backwards compatibility with the old script we map NombreCompleto to Nombres.
                                model.Nombres = reader["NombreCompleto"]?.ToString();
                                model.CorreoPrincipal = reader["Correo"]?.ToString();
                                
                                // Try read new columns 
                                try { model.PrimerApellido = reader["PrimerApellido"]?.ToString(); } catch {}
                                try { model.SegundoApellido = reader["SegundoApellido"]?.ToString(); } catch {}
                                try { model.TipoDocumento = reader["TipoDocumento"]?.ToString(); } catch {}
                                try { model.NumeroDocumento = reader["NumeroDocumento"]?.ToString(); } catch {}
                                
                                try { if (reader["FechaNacimiento"] != DBNull.Value) model.FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]).ToString("dd / MM / yyyy"); } catch {}
                                
                                try { model.Nacionalidad = reader["Nacionalidad"]?.ToString(); } catch {}
                                try { model.Sexo = reader["Sexo"]?.ToString(); } catch {}
                                try { model.CorreoSecundario = reader["CorreoSecundario"]?.ToString(); } catch {}
                                try { model.TelefonoMovil = reader["TelefonoMovil"]?.ToString(); } catch {}
                                try { model.TelefonoSecundario = reader["TelefonoSecundario"]?.ToString(); } catch {}
                                try { model.TipoContratacion = reader["TipoContratacion"]?.ToString(); } catch {}
                                
                                try { if (reader["FechaContratacion"] != DBNull.Value) model.FechaContratacion = Convert.ToDateTime(reader["FechaContratacion"]).ToString("dd / MM / yyyy"); } catch {}
                                
                                try { model.Estado = reader["Estado"]?.ToString(); } catch {}
                                try { model.Rol = reader["Rol"]?.ToString(); } catch {}
                                try { model.Entidad = reader["Entidad"]?.ToString(); } catch {}

                                // Fallbacks if columns don't exist yet
                                if (string.IsNullOrEmpty(model.PrimerApellido)) model.PrimerApellido = "";
                                if (string.IsNullOrEmpty(model.SegundoApellido)) model.SegundoApellido = "";
                                if (string.IsNullOrEmpty(model.Estado)) model.Estado = "Activo";
                                if (string.IsNullOrEmpty(model.Rol)) model.Rol = "Operador";
                                if (string.IsNullOrEmpty(model.Entidad)) model.Entidad = "Sin Entidad";
                            }
                            else
                            {
                                return RedirectToAction("Login", "Account");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error DB Profile: " + ex.Message);
            }

            // Para el layout
            ViewBag.NombreLayout = model.NombreCompleto;
            ViewBag.RolLayout = model.Rol;

            return View(model);
        }
        
        [HttpPost]
        public IActionResult Logout(bool expired = false)
        {
            Response.Cookies.Delete("AuthUserDocument");
            if (expired)
            {
                TempData["SessionExpired"] = true;
            }
            return RedirectToAction("Login", "Account");
        }
    }
}
