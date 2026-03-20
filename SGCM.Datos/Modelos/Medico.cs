namespace SGCM.Datos.Modelos
{
    public class Medico
    {
        public int IdMedico { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Matricula { get; set; }
        public string Telefono { get; set; }
        public string Email { get; set; }
        public int IdEspecialidad { get; set; }
        public decimal TarifaParticular { get; set; }
        public bool Activo { get; set; }

        // Propiedad de navegacion — trae el objeto completo, no solo el ID
        public Especialidad Especialidad { get; set; }

        // Propiedad calculada — se calcula sola, no se guarda en la BD
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public string NombreConEspecialidad =>
            $"Dr. {Apellido}, {Nombre} — {Especialidad?.Nombre ?? "Sin especialidad"}";
    }
}
