using System.Windows;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion.Vistas.HistorialMedico
{
    public partial class HistorialVista : Window
    {
        private readonly HistorialServicio _servicio;
        private readonly PacienteServicio _pacienteServicio;

        public HistorialVista()
        {
            InitializeComponent();
            _servicio = new HistorialServicio();
            _pacienteServicio = new PacienteServicio();
            CmbPaciente.ItemsSource = _pacienteServicio.ObtenerTodos();
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            if (CmbPaciente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un paciente.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            int idPaciente = (int)CmbPaciente.SelectedValue;
            GridHistorial.ItemsSource = _servicio.ObtenerPorPaciente(idPaciente);
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            var paciente = CmbPaciente.SelectedItem as Paciente;
            if (paciente == null)
            {
                MessageBox.Show("Seleccione un paciente primero.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new HistorialFormVista(paciente).ShowDialog();
            BtnBuscar_Click(sender, e);
        }
    }
}
