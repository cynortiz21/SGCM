using System;

namespace SGCM.Datos.Modelos
{
    public class HistorialMedico
    {
        public int IdHistorial { get; set; }
        public int IdCita { get; set; }
        public string Diagnostico { get; set; }
        public string Tratamiento { get; set; }
        public string Observaciones { get; set; }
        public DateTime FechaRegistro { get; set; }

        // Propiedad de navegacion
        public Cita Cita { get; set; }
    }
}
