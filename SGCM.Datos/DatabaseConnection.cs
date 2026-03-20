using System.Data.SqlClient;

namespace SGCM.Datos
{
    public class DatabaseConnection
    {
        
        private const string CadenaConexion =
             @"Server=Cc-nta-Software\SQLEXPRESS;Database=SGCM;Integrated Security=True;";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(CadenaConexion);
        }
    }
}
