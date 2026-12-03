using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class ClienteDAO
    {
        public List<Cliente> Listar(string filtro = "")
        {
            var lista = new List<Cliente>();
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = @"SELECT id_cliente, nome, cpf, telefone, email, endereco, data_cadastro 
                           FROM Clientes 
                           WHERE nome LIKE @filtro OR cpf LIKE @filtro 
                           ORDER BY nome";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@filtro", $"%{filtro}%");
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Cliente
                {
                    IdCliente = reader.GetInt32("id_cliente"),
                    Nome = reader.GetString("nome"),
                    Cpf = reader.GetString("cpf"),
                    Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? "" : reader.GetString("telefone"),
                    Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                    Endereco = reader.IsDBNull(reader.GetOrdinal("endereco")) ? "" : reader.GetString("endereco"),
                    DataCadastro = reader.GetDateTime("data_cadastro")
                });
            }
            return lista;
        }

        public void Inserir(Cliente c)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "INSERT INTO Clientes (nome, cpf, telefone, email, endereco) VALUES (@nome, @cpf, @tel, @email, @end)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@cpf", c.Cpf);
            cmd.Parameters.AddWithValue("@tel", c.Telefone);
            cmd.Parameters.AddWithValue("@email", c.Email);
            cmd.Parameters.AddWithValue("@end", c.Endereco);
            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Cliente c)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "UPDATE Clientes SET nome = @nome, cpf = @cpf, telefone = @tel, email = @email, endereco = @end WHERE id_cliente = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", c.Nome);
            cmd.Parameters.AddWithValue("@cpf", c.Cpf);
            cmd.Parameters.AddWithValue("@tel", c.Telefone);
            cmd.Parameters.AddWithValue("@email", c.Email);
            cmd.Parameters.AddWithValue("@end", c.Endereco);
            cmd.Parameters.AddWithValue("@id", c.IdCliente);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idCliente)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "DELETE FROM Clientes WHERE id_cliente = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idCliente);
            cmd.ExecuteNonQuery();
        }
    }
}