using System.Collections.Generic;
using System.Data.SqlClient;
using SGCM.Datos.Modelos;

namespace SGCM.Datos.Repositorios
{
    public class MedicoRepositorio
    {
        public List<Medico> ObtenerTodos()
        {
            var lista = new List<Medico>();

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT m.IdMedico, m.Nombre, m.Apellido, m.Matricula,
                             m.Telefono, m.Email, m.IdEspecialidad,
                             m.TarifaParticular, m.Activo,
                             e.Nombre AS NombreEspecialidad
                      FROM Medicos m
                      INNER JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
                      WHERE m.Activo = 1",
                    conexion);

                var lector = comando.ExecuteReader();
                while (lector.Read())
                {
                    lista.Add(new Medico
                    {
                        IdMedico = (int)lector["IdMedico"],
                        Nombre = lector["Nombre"].ToString(),
                        Apellido = lector["Apellido"].ToString(),
                        Matricula = lector["Matricula"].ToString(),
                        Telefono = lector["Telefono"].ToString(),
                        Email = lector["Email"].ToString(),
                        IdEspecialidad = (int)lector["IdEspecialidad"],
                        TarifaParticular = (decimal)lector["TarifaParticular"],
                        Activo = (bool)lector["Activo"],
                        Especialidad = new Especialidad
                        {
                            IdEspecialidad = (int)lector["IdEspecialidad"],
                            Nombre = lector["NombreEspecialidad"].ToString()
                        }
                    });
                }
            }
            return lista;
        }

        public Medico ObtenerPorId(int id)
        {
            Medico medico = null;

            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"SELECT m.IdMedico, m.Nombre, m.Apellido, m.Matricula,
                             m.Telefono, m.Email, m.IdEspecialidad,
                             m.TarifaParticular, m.Activo,
                             e.Nombre AS NombreEspecialidad
                      FROM Medicos m
                      INNER JOIN Especialidades e ON m.IdEspecialidad = e.IdEspecialidad
                      WHERE m.IdMedico = @Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", id);
                var lector = comando.ExecuteReader();

                if (lector.Read())
                {
                    medico = new Medico
                    {
                        IdMedico = (int)lector["IdMedico"],
                        Nombre = lector["Nombre"].ToString(),
                        Apellido = lector["Apellido"].ToString(),
                        Matricula = lector["Matricula"].ToString(),
                        Telefono = lector["Telefono"].ToString(),
                        Email = lector["Email"].ToString(),
                        IdEspecialidad = (int)lector["IdEspecialidad"],
                        TarifaParticular = (decimal)lector["TarifaParticular"],
                        Activo = (bool)lector["Activo"],
                        Especialidad = new Especialidad
                        {
                            IdEspecialidad = (int)lector["IdEspecialidad"],
                            Nombre = lector["NombreEspecialidad"].ToString()
                        }
                    };
                }
            }
            return medico;
        }

        public void Agregar(Medico medico)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"INSERT INTO Medicos 
                      (Nombre, Apellido, Matricula, Telefono, Email, IdEspecialidad, TarifaParticular, Activo)
                      VALUES 
                      (@Nombre, @Apellido, @Matricula, @Telefono, @Email, @IdEsp, @Tarifa, 1)",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", medico.Nombre);
                comando.Parameters.AddWithValue("@Apellido", medico.Apellido);
                comando.Parameters.AddWithValue("@Matricula", medico.Matricula);
                comando.Parameters.AddWithValue("@Telefono", medico.Telefono ?? "");
                comando.Parameters.AddWithValue("@Email", medico.Email ?? "");
                comando.Parameters.AddWithValue("@IdEsp", medico.IdEspecialidad);
                comando.Parameters.AddWithValue("@Tarifa", medico.TarifaParticular);
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Medico medico)
        {
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    @"UPDATE Medicos 
                      SET Nombre=@Nombre, Apellido=@Apellido, Matricula=@Matricula,
                          Telefono=@Telefono, Email=@Email, 
                          IdEspecialidad=@IdEsp, TarifaParticular=@Tarifa
                      WHERE IdMedico=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Nombre", medico.Nombre);
                comando.Parameters.AddWithValue("@Apellido", medico.Apellido);
                comando.Parameters.AddWithValue("@Matricula", medico.Matricula);
                comando.Parameters.AddWithValue("@Telefono", medico.Telefono ?? "");
                comando.Parameters.AddWithValue("@Email", medico.Email ?? "");
                comando.Parameters.AddWithValue("@IdEsp", medico.IdEspecialidad);
                comando.Parameters.AddWithValue("@Tarifa", medico.TarifaParticular);
                comando.Parameters.AddWithValue("@Id", medico.IdMedico);
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            // Baja logica igual que Pacientes
            using (var conexion = DatabaseConnection.ObtenerConexion())
            {
                conexion.Open();
                var comando = new SqlCommand(
                    "UPDATE Medicos SET Activo=0 WHERE IdMedico=@Id",
                    conexion);

                comando.Parameters.AddWithValue("@Id", id);
                comando.ExecuteNonQuery();
            }
        }
    }
}
