namespace SGCM.Datos.Modelos
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public string Rol { get; set; }
        public int? IdMedico { get; set; } // nullable — solo rol Medico

        // Propiedad de navegacion
        public Medico Medico { get; set; }
    }
}
