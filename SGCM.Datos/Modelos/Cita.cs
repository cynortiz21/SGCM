using System;

namespace SGCM.Datos.Modelos
{
    public class Cita
    {
        public int IdCita { get; set; }
        public int IdPaciente { get; set; }
        public int IdMedico { get; set; }
        public DateTime FechaHora { get; set; }
        public string Motivo { get; set; }
        public string Estado { get; set; }

        // Propiedades de navegacion
        public Paciente Paciente { get; set; }
        public Medico Medico { get; set; }
        public string ResumenCita => 
        $"{FechaHora:dd/MM/yyyy} {FechaHora:HH:mm} — Dr. {Medico?.NombreCompleto}";
    }
}

