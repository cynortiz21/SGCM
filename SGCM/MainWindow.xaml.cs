using SGCM.Presentacion.Vistas.Citas;
using SGCM.Presentacion.Vistas.Facturacion;
using SGCM.Presentacion.Vistas.HistorialMedico;
using SGCM.Presentacion.Vistas.Medicos;
using SGCM.Presentacion.Vistas.ObrasSociales;
using SGCM.Presentacion.Vistas.Pacientes;
using System.Windows;

namespace SGCM.Presentacion
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConfigurarMenuPorRol();

            if (SesionActual.EsMedico)
                this.Loaded += MainWindow_Loaded;
        }

        private void ConfigurarMenuPorRol()
        {
            if (SesionActual.EsAdministrador)
            {
                // Ve todo — no se oculta nada
            }
            else if (SesionActual.EsRecepcionista)
            {
                BtnMedicos.Visibility = Visibility.Collapsed;
                BtnUsuarios.Visibility = Visibility.Collapsed;
            }
            else if (SesionActual.EsMedico)
            {
                BtnPacientes.Visibility = Visibility.Collapsed;
                BtnMedicos.Visibility = Visibility.Collapsed;
                BtnObrasSociales.Visibility = Visibility.Collapsed;
                BtnFacturacion.Visibility = Visibility.Collapsed;
                BtnFlujo.Visibility = Visibility.Collapsed;
                BtnUsuarios.Visibility = Visibility.Collapsed;
            }
        }

        // MainWindow queda abierto para cerrar sesión
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var misCitas = new MisCitasVista();
            misCitas.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            misCitas.ShowDialog();
        }

        private void BtnFlujo_Click(object sender, RoutedEventArgs e)
        {
            new FlujodeAtencionVista().ShowDialog();
        }

        private void BtnPacientes_Click(object sender, RoutedEventArgs e)
        {
            new PacientesVista().ShowDialog();
        }

        private void BtnMedicos_Click(object sender, RoutedEventArgs e)
        {
            new MedicosVista().ShowDialog();
        }

        private void BtnCitas_Click(object sender, RoutedEventArgs e)
        {
            new CitasVista().ShowDialog();
        }

        private void BtnObrasSociales_Click(object sender, RoutedEventArgs e)
        {
            new ObrasSocialesVista().ShowDialog();
        }

        private void BtnFacturacion_Click(object sender, RoutedEventArgs e)
        {
            new FacturacionVista().ShowDialog();
        }

        private void BtnHistorial_Click(object sender, RoutedEventArgs e)
        {
            new HistorialVista().ShowDialog();
        }

        private void BtnUsuarios_Click(object sender, RoutedEventArgs e)
        {
            new UsuariosVista().ShowDialog();
        }

        private void BtnCerrarSesion_Click(object sender, RoutedEventArgs e)
        {
            var resultado = MessageBox.Show(
                "¿Confirmas que deseas cerrar la sesion?",
                "Cerrar sesion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado == MessageBoxResult.Yes)
            {
                SesionActual.UsuarioLogueado = null;
                new LoginVista().Show();
                Close();
            }
        }
    }
}