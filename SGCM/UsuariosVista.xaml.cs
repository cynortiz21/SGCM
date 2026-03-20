using System.Windows;
using SGCM.Negocio.Servicios;
using SGCM.Datos.Modelos;

namespace SGCM.Presentacion
{
    public partial class UsuariosVista : Window
    {
        private readonly UsuarioServicio _servicio;

        public UsuariosVista()
        {
            InitializeComponent();
            _servicio = new UsuarioServicio();
            Cargar();
        }

        private void Cargar()
        {
            GridUsuarios.ItemsSource = _servicio.ObtenerTodos();
        }

        private void BtnNuevo_Click(object sender, RoutedEventArgs e)
        {
            new UsuarioFormVista().ShowDialog();
            Cargar();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            var usuario = GridUsuarios.SelectedItem as Usuario;
            if (usuario == null)
            {
                MessageBox.Show("Seleccione un usuario.",
                    "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (usuario.NombreUsuario == "admin")
            {
                MessageBox.Show("No se puede eliminar el usuario administrador.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var r = MessageBox.Show(
                $"¿Eliminar el usuario '{usuario.NombreUsuario}'?",
                "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (r == MessageBoxResult.Yes)
            {
                _servicio.Eliminar(usuario.IdUsuario);
                Cargar();
            }
        }
    }
}
