using System.ComponentModel.DataAnnotations;

namespace PruebaTecnica.Models
{
    public class LoginViewModel
    {
        public string DocumentType { get; set; } = "DNI";

        [Required(ErrorMessage = "El usuario es requerido.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "La contraseña es requerida.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
