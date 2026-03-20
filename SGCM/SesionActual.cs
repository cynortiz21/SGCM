using SGCM.Datos.Modelos;

namespace SGCM.Presentacion
{
    public static class SesionActual
    {
        public static Usuario? UsuarioLogueado { get; set; }

        public static bool EsAdministrador => UsuarioLogueado?.Rol == "Administrador";
        public static bool EsRecepcionista => UsuarioLogueado?.Rol == "Recepcionista";
        public static bool EsMedico => UsuarioLogueado?.Rol == "Medico";

        // Acceso directo al medico logueado — muy util en la vista del medico
        public static Medico? MedicoActual => UsuarioLogueado?.Medico;
    }
}
