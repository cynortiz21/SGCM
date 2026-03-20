using SGCM.Datos.Modelos;
using SGCM.Negocio.Servicios;
using System.Windows;
using System.Windows.Media;

namespace SGCM.Presentacion.Vistas.Pacientes
{
    public partial class PacientesVista : Window
    {
        private readonly PacienteServicio _servicio;

        public PacientesVista()
        {
            InitializeComponent();
            _servicio = new PacienteServicio();
            CargarPacientes();

            // ocultar botón eliminar si no es administrador
            BtnEliminar.IsEnabled = SesionActual.EsAdministrador;
        }

        private void CargarPacientes()
        {
            GridPacientes.ItemsSource = _servicio.ObtenerTodos();
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            var form = new PacienteFormVista();
            form.ShowDialog();
            CargarPacientes(); // refrescar la tabla al volver
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            var paciente = GridPacientes.SelectedItem as Paciente;
            if (paciente == null)
            {
                MessageBox.Show("Seleccione un paciente para editar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var form = new PacienteFormVista(paciente);
            form.ShowDialog();
            CargarPacientes();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var paciente = GridPacientes.SelectedItem as Paciente;
            if (paciente == null)
            {
                MessageBox.Show("Seleccione un paciente para eliminar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Esta seguro que desea eliminar a {paciente.NombreCompleto}?",
                "Confirmar eliminacion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                _servicio.Eliminar(paciente.IdPaciente,
                    SesionActual.UsuarioLogueado?.Rol ?? "");
                CargarPacientes();
            }
        }
    }
}
