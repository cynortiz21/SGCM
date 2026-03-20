using System;

namespace SGCM.Datos.Modelos
{
    public class Factura
    {
        public int IdFactura { get; set; }
        public int IdCita { get; set; }
        public DateTime FechaEmision { get; set; }
        public string TipoTarifa { get; set; }    // "Particular" o "ObraSocial"
        public decimal MontoTotal { get; set; }
        public bool Pagado { get; set; }

        // Propiedad de navegacion
        public Cita Cita { get; set; }
    }
}
