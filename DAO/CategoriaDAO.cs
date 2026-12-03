using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class CategoriaDAO
    {
        public List<Categoria> ListarTodas()
        {
            var lista = new List<Categoria>();
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "SELECT id_categoria, nome, descricao FROM Categorias ORDER BY nome";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Categoria
                {
                    IdCategoria = reader.GetInt32("id_categoria"),
                    Nome = reader.GetString("nome"),
                    Descricao = reader.IsDBNull(reader.GetOrdinal("descricao")) ? "" : reader.GetString("descricao")
                });
            }
            return lista;
        }

        public void Inserir(Categoria cat)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "INSERT INTO Categorias (nome, descricao) VALUES (@nome, @desc)";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", cat.Nome);
            cmd.Parameters.AddWithValue("@desc", cat.Descricao);
            cmd.ExecuteNonQuery();
        }

        public void Atualizar(Categoria cat)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "UPDATE Categorias SET nome = @nome, descricao = @desc WHERE id_categoria = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@nome", cat.Nome);
            cmd.Parameters.AddWithValue("@desc", cat.Descricao);
            cmd.Parameters.AddWithValue("@id", cat.IdCategoria);
            cmd.ExecuteNonQuery();
        }

        public void Excluir(int idCategoria)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "DELETE FROM Categorias WHERE id_categoria = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idCategoria);
            cmd.ExecuteNonQuery();
        }
    }
}