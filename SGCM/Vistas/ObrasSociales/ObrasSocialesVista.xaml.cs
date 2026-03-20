using System.Windows;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion.Vistas.ObrasSociales
{
    public partial class ObrasSocialesVista : Window
    {
        private readonly ObraSocialServicio _servicio;

        public ObrasSocialesVista()
        {
            InitializeComponent();
            _servicio = new ObraSocialServicio();
            CargarObrasSociales();

            // MEJORA: ocultar botón eliminar si no es administrador
            BtnEliminar.IsEnabled = SesionActual.EsAdministrador;
        }

        private void CargarObrasSociales()
        {
            GridOS.ItemsSource = _servicio.ObtenerTodas();
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            new ObraSocialFormVista().ShowDialog();
            CargarObrasSociales();
        }

        private void BtnEditar_Click(object sender, RoutedEventArgs e)
        {
            var os = GridOS.SelectedItem as ObraSocial;
            if (os == null)
            {
                MessageBox.Show("Seleccione una obra social para editar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            new ObraSocialFormVista(os).ShowDialog();
            CargarObrasSociales();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var os = GridOS.SelectedItem as ObraSocial;
            if (os == null)
            {
                MessageBox.Show("Seleccione una obra social para eliminar.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show(
                $"¿Esta seguro que desea eliminar {os.Nombre}?",
                "Confirmar eliminacion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                _servicio.Eliminar(os.IdObraSocial,
                    SesionActual.UsuarioLogueado?.Rol ?? "");
                CargarObrasSociales();
            }
        }
    }
}