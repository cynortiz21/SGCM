using System.Windows;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion.Vistas.Facturacion
{
    public partial class TicketVista : Window
    {
        public TicketVista(Factura factura)
        {
            InitializeComponent();
            CargarTicket(factura);
        }

        private void CargarTicket(Factura factura)
        {
            // Numero y fecha
            TxtNumFactura.Text = $"N° {factura.IdFactura:D6}";
            TxtFecha.Text = factura.FechaEmision.ToString("dd/MM/yyyy HH:mm");

            // Paciente
            TxtPaciente.Text = factura.Cita.Paciente.NombreCompleto;
            TxtDNI.Text = $"DNI: {factura.Cita.Paciente.DNI}";

            // Cobertura — el momento donde brilla la logica de negocio
            if (factura.TipoTarifa == "Particular")
            {
                TxtCobertura.Text = "Paciente Particular";
            }
            else
            {
                TxtCobertura.Text = $"Obra Social: {factura.Cita.Paciente.ObraSocial?.Nombre}";
                if (!string.IsNullOrEmpty(factura.Cita.Paciente.NumAfiliado))
                    TxtCobertura.Text += $" — Afiliado: {factura.Cita.Paciente.NumAfiliado}";
            }

            // Medico y fecha de cita
            TxtMedico.Text = $"Dr. {factura.Cita.Medico.NombreCompleto}";
            TxtFechaCita.Text = $"Fecha de consulta: {factura.Cita.FechaHora:dd/MM/yyyy HH:mm}";

            // Monto
            TxtMonto.Text = $"$ {factura.MontoTotal:N2}";
            TxtTipoTarifa.Text = factura.TipoTarifa == "Particular"
                                 ? "Tarifa particular"
                                 : "Tarifa obra social";
            TxtTotal.Text = $"$ {factura.MontoTotal:N2}";
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
