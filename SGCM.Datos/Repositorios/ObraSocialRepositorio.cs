using System.Collections.Generic;
using System.Data.SqlClient;
using SGCM.Datos.Modelos;

namespace SGCM.Datos.Repositorios
{
    public class ObraSocialRepositorio
    {
        public List<ObraSocial> ObtenerTodas()
        {
            var lista = new List<ObraSocial>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                 "SELECT IdObraSocial, Nombre, Telefono, TarifaConsulta FROM ObrasSociales WHERE Activo = 1",
                         conexion);

                var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    lista.Add(new ObraSocial
                    {
                        IdObraSocial = (int)lector["IdObraSocial"],
                        Nombre = lector["Nombre"].ToString(),
                        Telefono = lector["Telefono"].ToString(),
                        TarifaConsulta = (decimal)lector["TarifaConsulta"]
                    });
                }
            }
            return lista;
        }

        public ObraSocial ObtenerPorId(int id)
        {
            ObraSocial obraSocial = null;

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "SELECT IdObraSocial, Nombre, Telefono, TarifaConsulta FROM ObrasSociales WHERE IdObraSocial = @Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", id);
                var lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    obraSocial = new ObraSocial
                    {
                        IdObraSocial = (int)lector["IdObraSocial"],
                        Nombre = lector["Nombre"].ToString(),
                        Telefono = lector["Telefono"].ToString(),
                        TarifaConsulta = (decimal)lector["TarifaConsulta"]
                    };
                }
            }
            return obraSocial;
        }

        public void Agregar(ObraSocial obraSocial)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"INSERT INTO ObrasSociales (Nombre, Telefono, TarifaConsulta) 
                      VALUES (@Nombre, @Telefono, @Tarifa)",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", obraSocial.Nombre);
                comando.Parameters.AddWithValue("@Telefono", obraSocial.Telefono ?? "");
                comando.Parameters.AddWithValue("@Tarifa", obraSocial.TarifaConsulta);
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(ObraSocial obraSocial)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"UPDATE ObrasSociales 
                      SET Nombre=@Nombre, Telefono=@Telefono, TarifaConsulta=@Tarifa 
                      WHERE IdObraSocial=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", obraSocial.Nombre);
                comando.Parameters.AddWithValue("@Telefono", obraSocial.Telefono ?? "");
                comando.Parameters.AddWithValue("@Tarifa", obraSocial.TarifaConsulta);
                comando.Parameters.AddWithValue("@Id", obraSocial.IdObraSocial);
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "UPDATE ObrasSociales SET Activo=0 WHERE IdObraSocial=@Id",
                    conexion);
                comando.Parameters.AddWithValue("@Id", id);
                comando.ExecuteNonQuery();
            }
        }
    }
}
