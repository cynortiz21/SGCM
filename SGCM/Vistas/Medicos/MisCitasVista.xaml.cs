using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using SGCM.Presentacion.Vistas.HistorialMedico;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SGCM.Presentacion.Vistas.Medicos
{
    public partial class MisCitasVista : Window
    {
        private readonly CitaServicio _citaServicio;
        private readonly PacienteServicio _pacienteServicio;
        private Medico? _medicoActual;

        public MisCitasVista()
        {
            InitializeComponent();
            _citaServicio = new CitaServicio();
            _pacienteServicio = new PacienteServicio();
            _medicoActual = SesionActual.MedicoActual;

            ConfigurarSaludo();
            CargarCitasDelDia();
        }

        private void ConfigurarSaludo()
        {
            var hora = DateTime.Now.Hour;
            string saludo = hora < 12 ? "Buenos dias" :
                            hora < 18 ? "Buenas tardes" : "Buenas noches";

            // Detecta si es Dr. o Dra. por el nombre del medico
            //  si el nombre termina en 'a' es Dra.
            string titulo = _medicoActual?.Nombre?.TrimEnd().EndsWith("a") == true
                ? "Dra." : "Dr.";

            TxtSaludo.Text = $"{saludo}, {titulo} {_medicoActual?.Apellido}";
            TxtEspecialidad.Text =
                $"Especialidad: {_medicoActual?.Especialidad?.Nombre} " +
                $"| Matricula: {_medicoActual?.Matricula}";
            TxtFechaHoy.Text =
                $"Hoy es {DateTime.Now:dddd dd 'de' MMMM 'de' yyyy}";
        }

        private void CargarCitasDelDia()
        {
            if (_medicoActual == null) return;

            // Filtrar citas de HOY para ESTE médico
            var todasLasCitas = _citaServicio.ObtenerTodas();
            var citasHoy = todasLasCitas
                .Where(c => c.IdMedico == _medicoActual.IdMedico &&
                            c.FechaHora.Date == DateTime.Today &&
                            c.Estado != "Cancelada")
                .OrderBy(c => c.FechaHora)
                .ToList();

            GridCitas.ItemsSource = citasHoy;

            // Resumen del día
            int pendientes = citasHoy.Count(c => c.Estado == "Pendiente");
            int realizadas = citasHoy.Count(c => c.Estado == "Realizada");

            TxtResumen.Text = citasHoy.Count == 0
                ? "No tiene citas programadas para hoy."
                : $"Tiene {citasHoy.Count} cita(s) hoy — " +
                  $"{pendientes} pendiente(s), {realizadas} realizada(s)";
        }

        // Colorear filas según el horario
        private void GridCitas_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.DataContext is Cita cita)
            {
                if (cita.Estado == "Realizada")
                {
                    // Ya atendida → gris
                    e.Row.Background = new SolidColorBrush(
                        Color.FromRgb(242, 243, 244));
                    e.Row.Foreground = new SolidColorBrush(
                        Color.FromRgb(150, 160, 160));
                }
                else if (cita.FechaHora < DateTime.Now)
                {
                    // Pasada sin atender → naranja suave (alerta)
                    e.Row.Background = new SolidColorBrush(
                        Color.FromRgb(254, 245, 231));
                }
                else if (cita.FechaHora <= DateTime.Now.AddMinutes(30))
                {
                    // Próxima en menos de 30 min → verde
                    e.Row.Background = new SolidColorBrush(
                        Color.FromRgb(234, 250, 241));
                }
                else
                {
                    // Futura → azul claro
                    e.Row.Background = new SolidColorBrush(
                        Color.FromRgb(235, 245, 251));
                }
            }
        }

        // Mostrar datos del paciente al seleccionar una cita
        private void GridCitas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var cita = GridCitas.SelectedItem as Cita;
            if (cita == null)
            {
                PanelPaciente.Visibility = Visibility.Collapsed;
                BtnCargarHistorial.IsEnabled = false;
                return;
            }

            // Cargar datos completos del paciente
            var pacienteServicio = new PacienteServicio();
            var paciente = pacienteServicio.ObtenerPorId(cita.IdPaciente);

            // Mostrar panel de datos
            PanelPaciente.Visibility = Visibility.Visible;
            TxtPacienteNombre.Text = paciente?.NombreCompleto ?? "";
            TxtPacienteDNI.Text = $"DNI: {paciente?.DNI}";
            TxtPacienteTelefono.Text = $"Tel: {paciente?.Telefono ?? "Sin teléfono"}";

            TxtPacienteOS.Text = paciente?.EsParticular == true
                ? "Paciente Particular"
                : paciente?.ObraSocial?.Nombre ?? "Sin obra social";

            TxtPacienteAfiliado.Text = paciente?.EsParticular == true
                ? ""
                : $"Afiliado: {paciente?.NumAfiliado}";

            // Habilitar botón de historial
            BtnCargarHistorial.IsEnabled = true;
        }

        private void BtnCargarHistorial_Click(object sender, RoutedEventArgs e)
        {
            var cita = GridCitas.SelectedItem as Cita;
            if (cita == null) return;

            var paciente = _pacienteServicio.ObtenerPorId(cita.IdPaciente);
            new HistorialFormVista(paciente).ShowDialog();


            CargarCitasDelDia(); // refresca igual para mostrar el estado actualizado
        }

        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            CargarCitasDelDia();
        }
    }
}
