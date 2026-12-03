namespace SistemaPapelaria.Model
{
    public class Venda
    {
        public int IdVenda { get; set; }
        public int? IdCliente { get; set; }
        public string NomeCliente { get; set; } = string.Empty;
        public int IdUsuario { get; set; }
        public string NomeUsuario { get; set; } = string.Empty;
        public DateTime DataVenda { get; set; }
        public decimal ValorTotal { get; set; }
        public string FormaPagamento { get; set; } = "Dinheiro";
        public List<ItemVenda> Itens { get; set; } = new();
    }
}