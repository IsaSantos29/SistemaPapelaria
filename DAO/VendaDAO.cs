using MySql.Data.MySqlClient;
using SistemaPapelaria.Connection;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.DAO
{
    public class VendaDAO
    {
        public int RegistrarVenda(Venda venda)
        {
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();
            using var trans = conn.BeginTransaction();

            try
            {
                // 1. Inserir cabeçalho da venda
                string sqlVenda = @"INSERT INTO Vendas (id_cliente, id_usuario, valor_total, forma_pagamento) 
                                    VALUES (@idCli, @idUser, @total, @pag);
                                    SELECT LAST_INSERT_ID();";
                using var cmdVenda = new MySqlCommand(sqlVenda, conn, trans);
                cmdVenda.Parameters.AddWithValue("@idCli", venda.IdCliente.HasValue ? venda.IdCliente.Value : DBNull.Value);
                cmdVenda.Parameters.AddWithValue("@idUser", venda.IdUsuario);
                cmdVenda.Parameters.AddWithValue("@total", venda.ValorTotal);
                cmdVenda.Parameters.AddWithValue("@pag", venda.FormaPagamento);

                int idVendaGerada = Convert.ToInt32(cmdVenda.ExecuteScalar());

                // 2. Inserir itens, dar baixa automática no estoque e registrar movimentação
                foreach (var item in venda.Itens)
                {
                    // Verifica estoque disponível
                    string sqlCheck = "SELECT quantidade_atual FROM Estoque WHERE id_produto = @idProd FOR UPDATE";
                    using var cmdCheck = new MySqlCommand(sqlCheck, conn, trans);
                    cmdCheck.Parameters.AddWithValue("@idProd", item.IdProduto);
                    int saldoAtual = Convert.ToInt32(cmdCheck.ExecuteScalar());

                    if (saldoAtual < item.Quantidade)
                        throw new Exception($"Estoque insuficiente para o produto '{item.NomeProduto}'. Disponível: {saldoAtual}.");

                    // Insere item da venda
                    string sqlItem = @"INSERT INTO ItensVenda (id_venda, id_produto, quantidade, preco_unitario, subtotal) 
                                       VALUES (@idVenda, @idProd, @qtd, @preco, @sub)";
                    using var cmdItem = new MySqlCommand(sqlItem, conn, trans);
                    cmdItem.Parameters.AddWithValue("@idVenda", idVendaGerada);
                    cmdItem.Parameters.AddWithValue("@idProd", item.IdProduto);
                    cmdItem.Parameters.AddWithValue("@qtd", item.Quantidade);
                    cmdItem.Parameters.AddWithValue("@preco", item.PrecoUnitario);
                    cmdItem.Parameters.AddWithValue("@sub", item.Subtotal);
                    cmdItem.ExecuteNonQuery();

                    // Baixa automática no estoque
                    string sqlBaixa = "UPDATE Estoque SET quantidade_atual = quantidade_atual - @qtd WHERE id_produto = @idProd";
                    using var cmdBaixa = new MySqlCommand(sqlBaixa, conn, trans);
                    cmdBaixa.Parameters.AddWithValue("@qtd", item.Quantidade);
                    cmdBaixa.Parameters.AddWithValue("@idProd", item.IdProduto);
                    cmdBaixa.ExecuteNonQuery();

                    // Registra movimentação de saída
                    string sqlMov = @"INSERT INTO MovimentacoesEstoque (id_produto, id_usuario, tipo, quantidade, motivo) 
                                      VALUES (@idProd, @idUser, 'SAIDA', @qtd, @motivo)";
                    using var cmdMov = new MySqlCommand(sqlMov, conn, trans);
                    cmdMov.Parameters.AddWithValue("@idProd", item.IdProduto);
                    cmdMov.Parameters.AddWithValue("@idUser", venda.IdUsuario);
                    cmdMov.Parameters.AddWithValue("@qtd", item.Quantidade);
                    cmdMov.Parameters.AddWithValue("@motivo", $"Venda #{idVendaGerada}");
                    cmdMov.ExecuteNonQuery();
                }

                trans.Commit();
                return idVendaGerada;
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public List<Venda> ListarHistorico(DateTime? dataInicio = null, DateTime? dataFim = null)
        {
            var lista = new List<Venda>();
            using var conn = ConexaoMySQL.ObterConexao();
            conn.Open();

            string sql = @"SELECT v.id_venda, v.data_venda, v.valor_total, v.forma_pagamento,
                                  COALESCE(c.nome, 'Consumidor Balcão') AS nome_cliente,
                                  u.nome AS nome_usuario
                           FROM Vendas v
                           LEFT JOIN Clientes c ON v.id_cliente = c.id_cliente
                           INNER JOIN Usuarios u ON v.id_usuario = u.id_usuario
                           WHERE (@inicio IS NULL OR DATE(v.data_venda) >= DATE(@inicio))
                             AND (@fim IS NULL OR DATE(v.data_venda) <= DATE(@fim))
                           ORDER BY v.data_venda DESC";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@inicio", dataInicio.HasValue ? dataInicio.Value : DBNull.Value);
            cmd.Parameters.AddWithValue("@fim", dataFim.HasValue ? dataFim.Value : DBNull.Value);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                lista.Add(new Venda
                {
                    IdVenda = reader.GetInt32("id_venda"),
                    DataVenda = reader.GetDateTime("data_venda"),
                    ValorTotal = reader.GetDecimal("valor_total"),
                    FormaPagamento = reader.GetString("forma_pagamento"),
                    NomeCliente = reader.GetString("nome_cliente"),
                    NomeUsuario = reader.GetString("nome_usuario")
                });
            }
            return lista;
        }
    }
}
