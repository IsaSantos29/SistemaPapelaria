namespace SistemaPapelaria.Model
{
    public class Produto
    {
        public int IdProduto { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string CodigoBarras { get; set; } = string.Empty;
        public decimal PrecoCusto { get; set; }
        public decimal PrecoVenda { get; set; }
        public int IdCategoria { get; set; }
        public string NomeCategoria { get; set; } = string.Empty; // Auxiliar para exibição
        public int QuantidadeEstoque { get; set; } // Auxiliar da tabela Estoque
        public int EstoqueMinimo { get; set; } // Auxiliar da tabela Estoque
        public bool Ativo { get; set; } = true;
    }
}