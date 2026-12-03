namespace SistemaPapelaria.Model
{
    public class Categoria
    {
        public int IdCategoria { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;

        public override string ToString() => Nome;
    }
}