using System.Data.SqlClient;
using SGCM.Datos.Modelos;

namespace SGCM.Datos.Repositorios
{
    public class FacturaRepositorio
    {
        public int Agregar(Factura factura)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"INSERT INTO Facturas (IdCita, FechaEmision, TipoTarifa, MontoTotal, Pagado)
                      VALUES (@IdCita, GETDATE(), @TipoTarifa, @MontoTotal, 1);
                      SELECT SCOPE_IDENTITY();",
                    conexion);

                comando.Parameters.AddWithValue("@IdCita", factura.IdCita);
                comando.Parameters.AddWithValue("@TipoTarifa", factura.TipoTarifa);
                comando.Parameters.AddWithValue("@MontoTotal", factura.MontoTotal);

                return System.Convert.ToInt32(comando.ExecuteScalar());
            }
        }

        public Factura ObtenerPorCita(int idCita)
        {
            Factura factura = null;

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT f.IdFactura, f.IdCita, f.FechaEmision, 
                             f.TipoTarifa, f.MontoTotal, f.Pagado,
                             p.Nombre AS NombrePaciente, p.Apellido AS ApellidoPaciente,
                             p.DNI, p.NumAfiliado,
                             m.Nombre AS NombreMedico, m.Apellido AS ApellidoMedico,
                             o.Nombre AS NombreOS,
                             c.FechaHora
                      FROM Facturas f
                      INNER JOIN Citas     c ON f.IdCita     = c.IdCita
                      INNER JOIN Pacientes p ON c.IdPaciente = p.IdPaciente
                      INNER JOIN Medicos   m ON c.IdMedico   = m.IdMedico
                      LEFT  JOIN ObrasSociales o ON p.IdObraSocial = o.IdObraSocial
                      WHERE f.IdCita = @IdCita",
                    conexion);

                comando.Parameters.AddWithValue("@IdCita", idCita);
                var lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    factura = new Factura
                    {
                        IdFactura = (int)lector["IdFactura"],
                        IdCita = (int)lector["IdCita"],
                        FechaEmision = (System.DateTime)lector["FechaEmision"],
                        TipoTarifa = lector["TipoTarifa"].ToString(),
                        MontoTotal = (decimal)lector["MontoTotal"],
                        Pagado = (bool)lector["Pagado"],
                        Cita = new Cita
                        {
                            FechaHora = (System.DateTime)lector["FechaHora"],
                            Paciente = new Paciente
                            {
                                Nombre = lector["NombrePaciente"].ToString(),
                                Apellido = lector["ApellidoPaciente"].ToString(),
                                DNI = lector["DNI"].ToString(),
                                NumAfiliado = lector["NumAfiliado"].ToString(),
                                ObraSocial = lector["NombreOS"] == System.DBNull.Value
                                              ? null
                                              : new ObraSocial
                                              {
                                                  Nombre = lector["NombreOS"].ToString()
                                              }
                            },
                            Medico = new Medico
                            {
                                Nombre = lector["NombreMedico"].ToString(),
                                Apellido = lector["ApellidoMedico"].ToString()
                            }
                        }
                    };
                }
            }
            return factura;
        }
    }
}
