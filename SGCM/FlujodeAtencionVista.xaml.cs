using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;
using SGCM.Presentacion.Vistas.Facturacion;

namespace SGCM.Presentacion
{
    public partial class FlujodeAtencionVista : Window
    {
        private readonly PacienteServicio _pacienteServicio;
        private readonly CitaServicio _citaServicio;
        private Cita? _citaActiva;
        private Paciente? _pacienteActivo;
        private List<Paciente> _todosPacientes;

        public FlujodeAtencionVista()
        {
            InitializeComponent();
            _pacienteServicio = new PacienteServicio();
            _citaServicio = new CitaServicio();
            _todosPacientes = _pacienteServicio.ObtenerTodos();
            CmbPaciente.ItemsSource = _todosPacientes;
        }

        // Filtra el combo mientras el usuario escribe apellido o DNI
        private void TxtBuscarPaciente_TextChanged(object sender, TextChangedEventArgs e)
        {
            var texto = TxtBuscarPaciente.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(texto))
            {
                CmbPaciente.ItemsSource = _todosPacientes;
                return;
            }

            var filtrados = _todosPacientes
                .Where(p => p.Apellido.ToLower().Contains(texto) ||
                            p.DNI.Contains(texto))
                .ToList();

            CmbPaciente.ItemsSource = filtrados;

            // Si hay un solo resultado lo selecciona automaticamente
            if (filtrados.Count == 1)
                CmbPaciente.SelectedIndex = 0;
        }

        private void BtnBuscarCita_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPaciente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un paciente.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            int idPaciente = (int)CmbPaciente.SelectedValue;
            _pacienteActivo = CmbPaciente.SelectedItem as Paciente;

            var todasLasCitas = _citaServicio.ObtenerTodas();
            _citaActiva = todasLasCitas
                .Where(c => c.IdPaciente == idPaciente &&
                            c.Estado == "Pendiente")
                .OrderBy(c => c.FechaHora)
                .FirstOrDefault();

            if (_citaActiva == null)
            {
                MessageBox.Show(
                    $"{_pacienteActivo?.NombreCompleto} no tiene citas activas.\n\n" +
                    "Registre una cita desde el menu Citas / Turnos.",
                    "Sin cita activa",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                PanelPaso1.Opacity = 0.4;
                PanelPaso2.Opacity = 0.4;
                IconPaso1.Text = "⏳";
                TxtInfoCita.Text = "Busque el paciente para ver su cita activa";
                TxtInfoFactura.Text = "Listo para facturar cuando corresponda";
                BtnIrFacturacion.IsEnabled = false;
                return;
            }

            ActivarPasos();
        }

        private void ActivarPasos()
        {
            PanelPaso1.Opacity = 1.0;
            IconPaso1.Text = "✅";

            string cobertura = _pacienteActivo?.EsParticular == true
                ? "Particular"
                : _pacienteActivo?.ObraSocial?.Nombre ?? "Obra Social";

            TxtInfoCita.Text =
                $"Fecha: {_citaActiva?.FechaHora:dd/MM/yyyy} " +
                $"a las {_citaActiva?.FechaHora:HH:mm}\n" +
                $"Medico: Dr. {_citaActiva?.Medico?.NombreCompleto}\n" +
                $"Cobertura: {cobertura}";

            PanelPaso2.Opacity = 1.0;
            BtnIrFacturacion.IsEnabled = true;

            string tarifa = _pacienteActivo?.EsParticular == true
                ? $"Tarifa particular: ${_citaActiva?.Medico?.TarifaParticular:N2}"
                : $"Tarifa obra social: ${_pacienteActivo?.ObraSocial?.TarifaConsulta:N2}";

            // Facturacion es un acto administrativo independiente
            TxtInfoFactura.Text = tarifa;
        }

        private void BtnIrFacturacion_Click(object sender, RoutedEventArgs e)
        {
            if (_pacienteActivo == null) return;
            new FacturacionVista(_pacienteActivo.IdPaciente).ShowDialog();
            Close();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}