using MySql.Data.MySqlClient;

namespace SistemaPapelaria.Connection
{
    public class ConexaoMySQL
    {
        private static readonly string connectionString = 
            "Server=localhost;Port=3308;Database=papelaria_db;Uid=root;Pwd=santos;";

        public static MySqlConnection ObterConexao()
        {
            return new MySqlConnection(connectionString);
        }
    }
}