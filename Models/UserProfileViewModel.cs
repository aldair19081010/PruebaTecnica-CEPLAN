namespace PruebaTecnica.Models
{
    public class UserProfileViewModel
    {
        public string Nombres { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string FechaNacimiento { get; set; }
        public string Nacionalidad { get; set; }
        public string Sexo { get; set; }
        public string CorreoPrincipal { get; set; }
        public string CorreoSecundario { get; set; }
        public string TelefonoMovil { get; set; }
        public string TelefonoSecundario { get; set; }
        public string TipoContratacion { get; set; }
        public string FechaContratacion { get; set; }
        public string Estado { get; set; }
        public string Rol { get; set; }
        public string Entidad { get; set; }
        
        public string NombreCompleto => $"{PrimerApellido} {SegundoApellido}, {Nombres}";
    }
}
