using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class ProdutoDAO
    {
        public List<Produto> Listar(string busca = "", int idCategoria = 0, bool apenasEstoqueBaixo = false)
        {
            var lista = new List<Produto>();
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();

            string sql = @"SELECT p.id_produto, p.nome, p.codigo_barras, p.preco_custo, p.preco_venda, 
                                  p.id_categoria, c.nome AS nome_categoria, p.ativo,
                                  COALESCE(e.quantidade_atual, 0) AS quantidade_atual,
                                  COALESCE(e.estoque_minimo, 5) AS estoque_minimo
                           FROM Produtos p
                           INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
                           LEFT JOIN Estoque e ON p.id_produto = e.id_produto
                           WHERE p.ativo = TRUE
                             AND (p.nome LIKE @busca OR p.codigo_barras LIKE @busca)
                             AND (@idCat = 0 OR p.id_categoria = @idCat)
                             AND (@baixo = FALSE OR COALESCE(e.quantidade_atual, 0) <= COALESCE(e.estoque_minimo, 5))
                           ORDER BY p.nome";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@busca", $"%{busca}%");
            cmd.Parameters.AddWithValue("@idCat", idCategoria);
            cmd.Parameters.AddWithValue("@baixo", apenasEstoqueBaixo);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Produto
                {
                    IdProduto = reader.GetInt32("id_produto"),
                    Nome = reader.GetString("nome"),
                    CodigoBarras = reader.IsDBNull(reader.GetOrdinal("codigo_barras")) ? "" : reader.GetString("codigo_barras"),
                    PrecoCusto = reader.GetDecimal("preco_custo"),
                    PrecoVenda = reader.GetDecimal("preco_venda"),
                    IdCategoria = reader.GetInt32("id_categoria"),
                    NomeCategoria = reader.GetString("nome_categoria"),
                    QuantidadeEstoque = reader.GetInt32("quantidade_atual"),
                    EstoqueMinimo = reader.GetInt32("estoque_minimo"),
                    Ativo = reader.GetBoolean("ativo")
                });
            }
            return lista;
        }

        public void Inserir(Produto p)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            using var trans = conn.BeginTransaction();

            try
            {
                string sqlProd = @"INSERT INTO Produtos (nome, codigo_barras, preco_custo, preco_venda, id_categoria) 
                                   VALUES (@nome, @cod, @custo, @venda, @idCat);
                                   SELECT LAST_INSERT_ID();";
                using var cmdProd = new MySqlCommand(sqlProd, conn, trans);
                cmdProd.Parameters.AddWithValue("@nome", p.Nome);
                cmdProd.Parameters.AddWithValue("@cod", string.IsNullOrWhiteSpace(p.CodigoBarras) ? DBNull.Value : p.CodigoBarras);
                cmdProd.Parameters.AddWithValue("@custo", p.PrecoCusto);
                cmdProd.Parameters.AddWithValue("@venda", p.PrecoVenda);
                cmdProd.Parameters.AddWithValue("@idCat", p.IdCategoria);

                int idGerado = Convert.ToInt32(cmdProd.ExecuteScalar());

                string sqlEst = "INSERT INTO Estoque (id_produto, quantidade_atual, estoque_minimo) VALUES (@idProd, @qtd, @min)";
                using var cmdEst = new MySqlCommand(sqlEst, conn, trans);
                cmdEst.Parameters.AddWithValue("@idProd", idGerado);
                cmdEst.Parameters.AddWithValue("@qtd", p.QuantidadeEstoque);
                cmdEst.Parameters.AddWithValue("@min", p.EstoqueMinimo > 0 ? p.EstoqueMinimo : 5);
                cmdEst.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void Atualizar(Produto p)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            using var trans = conn.BeginTransaction();

            try
            {
                string sqlProd = @"UPDATE Produtos SET nome = @nome, codigo_barras = @cod, 
                                   preco_custo = @custo, preco_venda = @venda, id_categoria = @idCat 
                                   WHERE id_produto = @id";
                using var cmdProd = new MySqlCommand(sqlProd, conn, trans);
                cmdProd.Parameters.AddWithValue("@nome", p.Nome);
                cmdProd.Parameters.AddWithValue("@cod", string.IsNullOrWhiteSpace(p.CodigoBarras) ? DBNull.Value : p.CodigoBarras);
                cmdProd.Parameters.AddWithValue("@custo", p.PrecoCusto);
                cmdProd.Parameters.AddWithValue("@venda", p.PrecoVenda);
                cmdProd.Parameters.AddWithValue("@idCat", p.IdCategoria);
                cmdProd.Parameters.AddWithValue("@id", p.IdProduto);
                cmdProd.ExecuteNonQuery();

                string sqlEst = "UPDATE Estoque SET estoque_minimo = @min WHERE id_produto = @id";
                using var cmdEst = new MySqlCommand(sqlEst, conn, trans);
                cmdEst.Parameters.AddWithValue("@min", p.EstoqueMinimo);
                cmdEst.Parameters.AddWithValue("@id", p.IdProduto);
                cmdEst.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void Excluir(int idProduto)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            string sql = "UPDATE Produtos SET ativo = FALSE WHERE id_produto = @id";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", idProduto);
            cmd.ExecuteNonQuery();
        }

        public void MovimentarEstoque(int idProduto, int idUsuario, string tipo, int quantidade, string motivo)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            using var trans = conn.BeginTransaction();

            try
            {
                string operacao = tipo == "ENTRADA" ? "+" : "-";
                string sqlEst = $"UPDATE Estoque SET quantidade_atual = quantidade_atual {operacao} @qtd WHERE id_produto = @idProd";
                using var cmdEst = new MySqlCommand(sqlEst, conn, trans);
                cmdEst.Parameters.AddWithValue("@qtd", quantidade);
                cmdEst.Parameters.AddWithValue("@idProd", idProduto);
                cmdEst.ExecuteNonQuery();

                string sqlMov = @"INSERT INTO MovimentacoesEstoque (id_produto, id_usuario, tipo, quantidade, motivo) 
                                  VALUES (@idProd, @idUser, @tipo, @qtd, @motivo)";
                using var cmdMov = new MySqlCommand(sqlMov, conn, trans);
                cmdMov.Parameters.AddWithValue("@idProd", idProduto);
                cmdMov.Parameters.AddWithValue("@idUser", idUsuario);
                cmdMov.Parameters.AddWithValue("@tipo", tipo);
                cmdMov.Parameters.AddWithValue("@qtd", quantidade);
                cmdMov.Parameters.AddWithValue("@motivo", motivo);
                cmdMov.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}