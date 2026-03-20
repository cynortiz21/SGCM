using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SGCM.Presentacion.Vistas.Facturacion
{
    public partial class FacturacionVista : Window
    {
        private readonly FacturacionServicio _servicio;
        private readonly PacienteServicio _pacienteServicio;
        private readonly CitaServicio _citaServicio;

        public FacturacionVista()
        {
            InitializeComponent();
            _servicio = new FacturacionServicio();
            _pacienteServicio = new PacienteServicio();
            _citaServicio = new CitaServicio();

            CmbPaciente.ItemsSource = _pacienteServicio.ObtenerTodos();

            DtpDesde.SelectedDate = DateTime.Today;
            DtpHasta.SelectedDate = DateTime.Today;
        }
        
        public FacturacionVista(int idPaciente) : this()
        {
            // preselecciona el paciente y busca automáticamente
            CmbPaciente.SelectedValue = idPaciente;
            RbBuscarPaciente.IsChecked = true;
            BtnBuscar_Click(this, new RoutedEventArgs());
        }
        private void RbBuscar_Changed(object sender, RoutedEventArgs e)
        {
            if (PanelBuscarPaciente == null) return;

            if (RbBuscarPaciente.IsChecked == true)
            {
                PanelBuscarPaciente.Visibility = Visibility.Visible;
                PanelBuscarFecha.Visibility = Visibility.Collapsed;
            }
            else
            {
                PanelBuscarPaciente.Visibility = Visibility.Collapsed;
                PanelBuscarFecha.Visibility = Visibility.Visible;
            }

            GridCitas.ItemsSource = null;
            TxtContador.Text = "";
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var todasLasCitas = _citaServicio.ObtenerTodas();

                var citas = todasLasCitas
                    .Where(c => c.Estado == "Pendiente");

                if (RbBuscarPaciente.IsChecked == true)
                {
                    if (CmbPaciente.SelectedValue == null)
                        throw new Exception("Seleccione un paciente.");

                    int idPaciente = (int)CmbPaciente.SelectedValue;
                    citas = citas.Where(c => c.IdPaciente == idPaciente);
                }
                else
                {
                    if (DtpDesde.SelectedDate == null || DtpHasta.SelectedDate == null)
                        throw new Exception("Seleccione el rango de fechas.");

                    if (DtpDesde.SelectedDate > DtpHasta.SelectedDate)
                        throw new Exception("La fecha Desde no puede ser mayor que Hasta.");

                    var desde = DtpDesde.SelectedDate.Value.Date;
                    var hasta = DtpHasta.SelectedDate.Value.Date.AddHours(23).AddMinutes(59);

                    citas = citas.Where(c => c.FechaHora >= desde &&
                                             c.FechaHora <= hasta);
                }

                var resultado = citas.OrderBy(c => c.FechaHora).ToList();
                GridCitas.ItemsSource = resultado;

                TxtContador.Text = resultado.Count == 0
                    ? "No hay citas pendientes de cobro"
                    : $"{resultado.Count} cita(s) pendiente(s) de cobro";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnGenerarFactura_Click(object sender, RoutedEventArgs e)
        {
            var cita = GridCitas.SelectedItem as Cita;
            if (cita == null)
            {
                MessageBox.Show("Seleccione una cita para facturar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Confirma la facturacion?\n\n" +
                $"Paciente: {cita.Paciente.NombreCompleto}\n" +
                $"Medico:   Dr. {cita.Medico.NombreCompleto}\n" +
                $"Fecha:    {cita.FechaHora:dd/MM/yyyy} a las {cita.FechaHora:HH:mm}",
                "Confirmar facturacion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacion == MessageBoxResult.Yes)
            {
                try
                {
                    var factura = _servicio.GenerarFactura(cita.IdCita);
                    new TicketVista(factura).ShowDialog();
                    GridCitas.ItemsSource = null;
                    TxtContador.Text = "Factura generada. Busque la próxima cita.";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}