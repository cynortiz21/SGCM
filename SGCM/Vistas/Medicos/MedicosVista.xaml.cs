using System.Windows;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion.Vistas.Medicos
{
    public partial class MedicosVista : Window
    {
        private readonly MedicoServicio _servicio;

        public MedicosVista()
        {
            InitializeComponent();
            _servicio = new MedicoServicio();
            CargarMedicos();
        }

        private void CargarMedicos()
        {
            GridMedicos.ItemsSource = _servicio.ObtenerTodos();
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            new MedicoFormVista().ShowDialog();
            CargarMedicos();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            var medico = GridMedicos.SelectedItem as Medico;
            if (medico == null)
            {
                MessageBox.Show("Seleccione un medico para editar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new MedicoFormVista(medico).ShowDialog();
            CargarMedicos();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var medico = GridMedicos.SelectedItem as Medico;
            if (medico == null)
            {
                MessageBox.Show("Seleccione un medico para eliminar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Esta seguro que desea eliminar al Dr. {medico.NombreCompleto}?",
                "Confirmar eliminacion",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                _servicio.Eliminar(medico.IdMedico);
                CargarMedicos();
            }
        }
    }
}

