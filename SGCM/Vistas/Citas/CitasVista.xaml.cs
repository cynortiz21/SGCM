using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SGCM.Presentacion.Vistas.Citas
{
    public partial class CitasVista : Window
    {
        private readonly CitaServicio _servicio;  //modificador de campos
        private readonly MedicoServicio _medicoServicio;

        public CitasVista()
        {
            InitializeComponent();
            _servicio = new CitaServicio();
            _medicoServicio = new MedicoServicio();
            CargarFiltros();
            CargarCitas();
        }

        private void CargarFiltros()
        {
            // Combo medicos — con opcion "Todos"
            var medicos = _medicoServicio.ObtenerTodos();
            medicos.Insert(0, new Medico
            {
                IdMedico = 0,
                Nombre = "Todos",
                Apellido = "",
                Especialidad = new Especialidad { Nombre = "" }
            });
            CmbFiltroMedico.ItemsSource = medicos;
            CmbFiltroMedico.SelectedIndex = 0;

            // Combo estados
            CmbFiltroEstado.ItemsSource = new List<string>
            {
                "Todos", "Pendiente", "Cancelada", "Realizada"
            };
            CmbFiltroEstado.SelectedIndex = 0;
        }

        private void CargarCitas()
        {
            // Sin filtros — trae todas
            var citas = _servicio.ObtenerFiltradas(null, null, null, "Todos");
            GridCitas.ItemsSource = citas;
            ActualizarContador(citas.Count);
        }

        private void BtnFiltrar_Click(object sender, RoutedEventArgs e)
        {
            // Leer filtros
            int? idMedico = null;
            if (CmbFiltroMedico.SelectedValue is int id && id != 0)
                idMedico = id;

            System.DateTime? fechaDesde = DtpDesde.SelectedDate;
            System.DateTime? fechaHasta = DtpHasta.SelectedDate;

            string estado = CmbFiltroEstado.SelectedItem?.ToString() ?? "Todos";

            // Validar rango de fechas
            if (fechaDesde.HasValue && fechaHasta.HasValue
                && fechaDesde > fechaHasta)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser mayor que 'Hasta'.",
                    "Error en filtro", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var citas = _servicio.ObtenerFiltradas(idMedico, fechaDesde, fechaHasta, estado);
            GridCitas.ItemsSource = citas;
            ActualizarContador(citas.Count);
        }

        private void BtnLimpiar_Click(object sender, RoutedEventArgs e)
        {
            // Resetear todos los filtros
            CmbFiltroMedico.SelectedIndex = 0;
            CmbFiltroEstado.SelectedIndex = 0;
            DtpDesde.SelectedDate = null;
            DtpHasta.SelectedDate = null;
            CargarCitas();
        }

        // Colorear filas segun estado — esto es lo que hace la vista prolija
        private void GridCitas_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            if (e.Row.DataContext is Cita cita)
            {
                switch (cita.Estado)
                {
                    case "Pendiente":
                        e.Row.Background = new SolidColorBrush(
                            Color.FromRgb(235, 245, 251)); // azul claro
                        break;
                    
                    case "Realizada":
                        e.Row.Background = new SolidColorBrush(
                            Color.FromRgb(253, 254, 234)); // amarillo claro
                        break;
                    case "Cancelada":
                        e.Row.Background = new SolidColorBrush(
                            Color.FromRgb(242, 243, 244)); // gris claro
                        e.Row.Foreground = new SolidColorBrush(
                            Color.FromRgb(170, 183, 184)); // texto gris
                        break;
                }
            }
        }

        private void ActualizarContador(int cantidad)
        {
            TxtContador.Text = cantidad == 0
                ? "No se encontraron citas"
                : $"Mostrando {cantidad} cita(s)";

            // Contador del dia de hoy
            var todasHoy = _servicio.ObtenerFiltradas(null,
                DateTime.Today, DateTime.Today.AddHours(23).AddMinutes(59), "Todos");

            int pendHoy = todasHoy.Count(c => c.Estado == "Pendiente");
            int realHoy = todasHoy.Count(c => c.Estado == "Realizada");
            int cancelHoy = todasHoy.Count(c => c.Estado == "Cancelada");

            TxtResumenDia.Text =
                $"Hoy: {pendHoy} pendiente(s)   " +
                $"{realHoy} realizada(s)   " +
                $"{cancelHoy} cancelada(s)";
        }
        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            new CitaFormVista().ShowDialog();
            CargarCitas();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e)
        {
            var cita = GridCitas.SelectedItem as Cita;
            if (cita == null)
            {
                MessageBox.Show("Seleccione una cita para cancelar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cita.Estado == "Cancelada")
            {
                MessageBox.Show("Esta cita ya está cancelada.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (cita.Estado == "Realizada")
            {
                MessageBox.Show("No se puede cancelar una cita ya realizada.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Confirma cancelar la cita de {cita.Paciente.NombreCompleto} " +
                $"del {cita.FechaHora:dd/MM/yyyy} a las {cita.FechaHora:HH:mm}?",
                "Confirmar cancelacion",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                _servicio.ActualizarEstado(cita.IdCita, "Cancelada");
                CargarCitas();
            }
        }
    }
}
