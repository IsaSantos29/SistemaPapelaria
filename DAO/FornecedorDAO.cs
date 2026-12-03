using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class FornecedorDAO
    {
        public List<Fornecedor> ListarTodos()
        {
            var lista = new List<Fornecedor>();
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "SELECT id_fornecedor, razao_social, cnpj, telefone, email, cidade FROM Fornecedores ORDER BY razao_social";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Fornecedor
                {
                    IdFornecedor = reader.GetInt32("id_fornecedor"),
                    RazaoSocial = reader.GetString("razao_social"),
                    Cnpj = reader.GetString("cnpj"),
                    Telefone = reader.IsDBNull(reader.GetOrdinal("telefone")) ? "" : reader.GetString("telefone"),
                    Email = reader.IsDBNull(reader.GetOrdinal("email")) ? "" : reader.GetString("email"),
                    Cidade = reader.IsDBNull(reader.GetOrdinal("cidade")) ? "" : reader.GetString("cidade")
                });
            }
            return lista;
        }

        public void Inserir(Fornecedor f)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "INSERT INTO Fornecedores (razao_social, cnpj, telefone, email, cidade) VALUES (@razao, @cnpj, @tel, @email, @cidade)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
            cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
            cmd.Parameters.AddWithValue("@tel", f.Telefone);
            cmd.Parameters.AddWithValue("@email", f.Email);
            cmd.Parameters.AddWithValue("@cidade", f.Cidade);
            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Fornecedor f)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "UPDATE Fornecedores SET razao_social = @razao, cnpj = @cnpj, telefone = @tel, email = @email, cidade = @cidade WHERE id_fornecedor = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@razao", f.RazaoSocial);
            cmd.Parameters.AddWithValue("@cnpj", f.Cnpj);
            cmd.Parameters.AddWithValue("@tel", f.Telefone);
            cmd.Parameters.AddWithValue("@email", f.Email);
            cmd.Parameters.AddWithValue("@cidade", f.Cidade);
            cmd.Parameters.AddWithValue("@id", f.IdFornecedor);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idFornecedor)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "DELETE FROM Fornecedores WHERE id_fornecedor = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idFornecedor);
            cmd.ExecuteNonQuery();
        }
    }
}