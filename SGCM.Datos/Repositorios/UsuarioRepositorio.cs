using System.Collections.Generic;
using System.Data.SqlClient;
using SGCM.Datos.Modelos;

namespace SGCM.Datos.Repositorios
{
    public class UsuarioRepositorio
    {
        public Usuario Login(string nombreUsuario, string password)
        {
            Usuario usuario = null;

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT u.IdUsuario, u.NombreUsuario, u.Password, u.Rol, u.IdMedico,
                             m.Nombre     AS NombreMedico,
                             m.Apellido   AS ApellidoMedico,
                             m.Matricula  AS MatriculaMedico,
                             m.TarifaParticular,
                             e.Nombre     AS NombreEspecialidad
                      FROM Usuarios u
                      LEFT JOIN Medicos       m ON u.IdMedico       = m.IdMedico
                      LEFT JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
                      WHERE u.NombreUsuario = @Usuario
                      AND   u.Password      = @Password",
                    conexion);

                comando.Parameters.AddWithValue("@Usuario", nombreUsuario);
                comando.Parameters.AddWithValue("@Password", password);

                var lector = comando.ExecuteReader();
                if (lector.Read())
                {
                    usuario = new Usuario
                    {
                        IdUsuario = (int)lector["IdUsuario"],
                        NombreUsuario = lector["NombreUsuario"].ToString(),
                        Password = lector["Password"].ToString(),
                        Rol = lector["Rol"].ToString(),
                        IdMedico = lector["IdMedico"] == System.DBNull.Value
                                        ? (int?)null
                                        : (int)lector["IdMedico"]
                    };

                    if (usuario.IdMedico.HasValue)
                    {
                        usuario.Medico = new Medico
                        {
                            IdMedico = usuario.IdMedico.Value,
                            Nombre = lector["NombreMedico"].ToString(),
                            Apellido = lector["ApellidoMedico"].ToString(),
                            Matricula = lector["MatriculaMedico"].ToString(),
                            TarifaParticular = (decimal)lector["TarifaParticular"],
                            Especialidad = new Especialidad
                            {
                                Nombre = lector["NombreEspecialidad"].ToString()
                            }
                        };
                    }
                }
            }
            return usuario;
        }

        public List<Usuario> ObtenerTodos()
        {
            var lista = new List<Usuario>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT u.IdUsuario, u.NombreUsuario, u.Password, u.Rol, u.IdMedico,
                             m.Nombre  AS NombreMedico,
                             m.Apellido AS ApellidoMedico,
                             e.Nombre  AS NombreEspecialidad
                      FROM Usuarios u
                      LEFT JOIN Medicos       m ON u.IdMedico       = m.IdMedico
                      LEFT JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
                      ORDER BY u.Rol, u.NombreUsuario",
                    conexion);

                var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    var usuario = new Usuario
                    {
                        IdUsuario = (int)lector["IdUsuario"],
                        NombreUsuario = lector["NombreUsuario"].ToString(),
                        Password = lector["Password"].ToString(),
                        Rol = lector["Rol"].ToString(),
                        IdMedico = lector["IdMedico"] == System.DBNull.Value
                                        ? (int?)null
                                        : (int)lector["IdMedico"]
                    };

                    if (usuario.IdMedico.HasValue)
                    {
                        usuario.Medico = new Medico
                        {
                            IdMedico = usuario.IdMedico.Value,
                            Nombre = lector["NombreMedico"].ToString(),
                            Apellido = lector["ApellidoMedico"].ToString(),
                            Especialidad = new Especialidad
                            {
                                Nombre = lector["NombreEspecialidad"].ToString()
                            }
                        };
                    }

                    lista.Add(usuario);
                }
            }
            return lista;
        }

        public void Agregar(Usuario usuario)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"INSERT INTO Usuarios (NombreUsuario, Password, Rol, IdMedico)
                      VALUES (@Usuario, @Password, @Rol, @IdMedico)",
                    conexion);

                comando.Parameters.AddWithValue("@Usuario", usuario.NombreUsuario);
                comando.Parameters.AddWithValue("@Password", usuario.Password);
                comando.Parameters.AddWithValue("@Rol", usuario.Rol);
                comando.Parameters.AddWithValue("@IdMedico",
                    (object)usuario.IdMedico ?? System.DBNull.Value);

                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idUsuario)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "DELETE FROM Usuarios WHERE IdUsuario = @Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", idUsuario);
                comando.ExecuteNonQuery();
            }
        }
    }
}