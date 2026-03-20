using SGCM.Datos.Modelos;
using SGCM.Datos.Repositorios;
using System;
using System.Collections.Generic;

namespace SGCM.Negocio.Servicios
{
    public class UsuarioServicio
    {
        private readonly UsuarioRepositorio _repositorio;

        public UsuarioServicio()
        {
            _repositorio = new UsuarioRepositorio();
        }

        public Usuario Login(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario))
                throw new Exception("Ingrese su usuario.");

            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Ingrese su password.");

            var usuario = _repositorio.Login(nombreUsuario, password);

            if (usuario == null)
                throw new Exception("Usuario o password incorrectos.");

            return usuario;
        }
        public List<Usuario> ObtenerTodos()
        {
            return _repositorio.ObtenerTodos();
        }

        public void Agregar(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                throw new Exception("El nombre de usuario es obligatorio.");
            if (string.IsNullOrWhiteSpace(usuario.Password))
                throw new Exception("El password es obligatorio.");

            _repositorio.Agregar(usuario);
        }

        public void Eliminar(int idUsuario)
        {
            _repositorio.Eliminar(idUsuario);
        }

    }

}