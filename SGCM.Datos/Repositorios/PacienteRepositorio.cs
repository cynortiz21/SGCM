using System.Collections.Generic;
using System.Data.SqlClient;
using SGCM.Datos.Modelos;

namespace SGCM.Datos.Repositorios
{
    public class PacienteRepositorio
    {
        public List<Paciente> ObtenerTodos()
        {
            var lista = new List<Paciente>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT p.IdPaciente, p.Nombre, p.Apellido, p.DNI, 
                             p.FechaNacimiento, p.Telefono, p.Email, p.Direccion,
                             p.IdObraSocial, p.NumAfiliado, p.Activo,
                             o.Nombre AS NombreOS, o.TarifaConsulta
                      FROM Pacientes p
                      LEFT JOIN ObrasSociales o ON p.IdObraSocial = o.IdObraSocial
                      WHERE p.Activo = 1",
                    conexion);

                var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    var paciente = new Paciente
                    {
                        IdPaciente = (int)lector["IdPaciente"],
                        Nombre = lector["Nombre"].ToString(),
                        Apellido = lector["Apellido"].ToString(),
                        DNI = lector["DNI"].ToString(),
                        FechaNacimiento = (System.DateTime)lector["FechaNacimiento"],
                        Telefono = lector["Telefono"].ToString(),
                        Email = lector["Email"].ToString(),
                        Direccion = lector["Direccion"].ToString(),
                        IdObraSocial = lector["IdObraSocial"] == System.DBNull.Value
                                          ? (int?)null
                                          : (int)lector["IdObraSocial"],
                        NumAfiliado = lector["NumAfiliado"].ToString(),
                        Activo = (bool)lector["Activo"]
                    };

                    // Si tiene obra social, carga el objeto de navegacion
                    if (paciente.IdObraSocial != null)
                    {
                        paciente.ObraSocial = new ObraSocial
                        {
                            IdObraSocial = (int)lector["IdObraSocial"],
                            Nombre = lector["NombreOS"].ToString(),
                            TarifaConsulta = (decimal)lector["TarifaConsulta"]
                        };
                    }

                    lista.Add(paciente);
                }
            }
            return lista;
        }

        public Paciente ObtenerPorId(int id)
        {
            Paciente paciente = null;

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT p.IdPaciente, p.Nombre, p.Apellido, p.DNI,
                             p.FechaNacimiento, p.Telefono, p.Email, p.Direccion,
                             p.IdObraSocial, p.NumAfiliado, p.Activo,
                             o.Nombre AS NombreOS, o.TarifaConsulta
                      FROM Pacientes p
                      LEFT JOIN ObrasSociales o ON p.IdObraSocial = o.IdObraSocial
                      WHERE p.IdPaciente = @Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", id);
                var lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    paciente = new Paciente
                    {
                        IdPaciente = (int)lector["IdPaciente"],
                        Nombre = lector["Nombre"].ToString(),
                        Apellido = lector["Apellido"].ToString(),
                        DNI = lector["DNI"].ToString(),
                        FechaNacimiento = (System.DateTime)lector["FechaNacimiento"],
                        Telefono = lector["Telefono"].ToString(),
                        Email = lector["Email"].ToString(),
                        Direccion = lector["Direccion"].ToString(),
                        IdObraSocial = lector["IdObraSocial"] == System.DBNull.Value
                                          ? (int?)null
                                          : (int)lector["IdObraSocial"],
                        NumAfiliado = lector["NumAfiliado"].ToString(),
                        Activo = (bool)lector["Activo"]
                    };

                    if (paciente.IdObraSocial != null)
                    {
                        paciente.ObraSocial = new ObraSocial
                        {
                            IdObraSocial = (int)lector["IdObraSocial"],
                            Nombre = lector["NombreOS"].ToString(),
                            TarifaConsulta = (decimal)lector["TarifaConsulta"]
                        };
                    }
                }
            }
            return paciente;
        }

        public void Agregar(Paciente paciente)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"INSERT INTO Pacientes 
                      (Nombre, Apellido, DNI, FechaNacimiento, Telefono, Email, Direccion, IdObraSocial, NumAfiliado, Activo)
                      VALUES 
                      (@Nombre, @Apellido, @DNI, @FechaNac, @Telefono, @Email, @Direccion, @IdOS, @NumAfil, 1)",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                comando.Parameters.AddWithValue("@Apellido", paciente.Apellido);
                comando.Parameters.AddWithValue("@DNI", paciente.DNI);
                comando.Parameters.AddWithValue("@FechaNac", paciente.FechaNacimiento);
                comando.Parameters.AddWithValue("@Telefono", paciente.Telefono ?? "");
                comando.Parameters.AddWithValue("@Email", paciente.Email ?? "");
                comando.Parameters.AddWithValue("@Direccion", paciente.Direccion ?? "");
                comando.Parameters.AddWithValue("@IdOS", (object)paciente.IdObraSocial ?? System.DBNull.Value);
                comando.Parameters.AddWithValue("@NumAfil", paciente.NumAfiliado ?? "");
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Paciente paciente)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"UPDATE Pacientes 
                      SET Nombre=@Nombre, Apellido=@Apellido, DNI=@DNI,
                          FechaNacimiento=@FechaNac, Telefono=@Telefono,
                          Email=@Email, Direccion=@Direccion,
                          IdObraSocial=@IdOS, NumAfiliado=@NumAfil
                      WHERE IdPaciente=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", paciente.Nombre);
                comando.Parameters.AddWithValue("@Apellido", paciente.Apellido);
                comando.Parameters.AddWithValue("@DNI", paciente.DNI);
                comando.Parameters.AddWithValue("@FechaNac", paciente.FechaNacimiento);
                comando.Parameters.AddWithValue("@Telefono", paciente.Telefono ?? "");
                comando.Parameters.AddWithValue("@Email", paciente.Email ?? "");
                comando.Parameters.AddWithValue("@Direccion", paciente.Direccion ?? "");
                comando.Parameters.AddWithValue("@IdOS", (object)paciente.IdObraSocial ?? System.DBNull.Value);
                comando.Parameters.AddWithValue("@NumAfil", paciente.NumAfiliado ?? "");
                comando.Parameters.AddWithValue("@Id", paciente.IdPaciente);
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            // Baja logica — no borra de la BD, solo marcar como inactivo
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "UPDATE Pacientes SET Activo=0 WHERE IdPaciente=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", id);
                comando.ExecuteNonQuery();
            }
        }
    }
}
