using System;
using System.Windows;
using SGCM.Negocio.Servicios;

namespace SGCM.Presentacion
{
    public partial class LoginVista : Window
    {
        private readonly UsuarioServicio _servicio;

        public LoginVista()
        {
            InitializeComponent();
            _servicio = new UsuarioServicio();
        }

        private void BtnIngresar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TxtError.Visibility = Visibility.Collapsed;

                var usuario = _servicio.Login(
                    TxtUsuario.Text.Trim(),
                    TxtPassword.Password.Trim());

                SesionActual.UsuarioLogueado = usuario;

                var mainWindow = new MainWindow();
                mainWindow.Show();
                Close();
            }
            catch (Exception ex)
            {
                TxtError.Text = ex.Message;
                TxtError.Visibility = Visibility.Visible;
            }
        }
    }
}