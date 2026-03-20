
using System.Collections.Generic;
using System.Data.SqlClient;
using SGCM.Datos.Modelos;

namespace SGCM.Datos.Repositorios
{
    public class EspecialidadRepositorio
    {
        public List<Especialidad> ObtenerTodas()
        {
            var lista = new List<Especialidad>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "SELECT IdEspecialidad, Nombre, Descripcion FROM Especialidades",
                    conexion);

                var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    lista.Add(new Especialidad
                    {
                        IdEspecialidad = (int)lector["IdEspecialidad"],
                        Nombre = lector["Nombre"].ToString(),
                        Descripcion = lector["Descripcion"].ToString()
                    });
                }
            }
            return lista;
        }

        public void Agregar(Especialidad especialidad)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "INSERT INTO Especialidades (Nombre, Descripcion) VALUES (@Nombre, @Descripcion)",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", especialidad.Nombre);
                comando.Parameters.AddWithValue("@Descripcion", especialidad.Descripcion ?? "");
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Especialidad especialidad)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "UPDATE Especialidades SET Nombre=@Nombre, Descripcion=@Descripcion WHERE IdEspecialidad=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", especialidad.Nombre);
                comando.Parameters.AddWithValue("@Descripcion", especialidad.Descripcion ?? "");
                comando.Parameters.AddWithValue("@Id", especialidad.IdEspecialidad);
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "DELETE FROM Especialidades WHERE IdEspecialidad=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", id);
                comando.ExecuteNonQuery();
            }
        }
    }
}