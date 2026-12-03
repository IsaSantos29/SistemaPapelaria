using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmVendas : Form
    {
        private readonly Usuario _usuarioLogado;
        private readonly ClienteDAO _cliDao = new();
        private readonly ProdutoDAO _prodDao = new();
        private readonly VendaDAO _vendaDao = new();
        private readonly List<ItemVenda> _carrinho = new();

        private ComboBox cmbCliente = new() { Left = 20, Top = 35, Width = 280, DropDownStyle = ComboBoxStyle.DropDownList };
        private ComboBox cmbPagamento = new() { Left = 320, Top = 35, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private ComboBox cmbProduto = new() { Left = 20, Top = 95, Width = 340, DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numQtd = new() { Left = 375, Top = 95, Width = 80, Minimum = 1, Maximum = 999, Value = 1 };
        private Label lblTotal = new() { Text = "Total: R$ 0,00", Left = 520, Top = 390, Width = 240, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.SeaGreen, TextAlign = ContentAlignment.MiddleRight };
        private DataGridView dgvCarrinho = new() { Left = 20, Top = 140, Width = 740, Height = 230, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmVendas(Usuario usuario)
        {
            _usuarioLogado = usuario;
            Text = "Registro de Venda (PDV)";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;

            cmbPagamento.Items.AddRange(new object[] { "Dinheiro", "Cartão de Crédito", "Cartão de Débito", "PIX" });
            cmbPagamento.SelectedIndex = 3;

            var btnAdicionar = new Button { Text = "+ Adicionar Item", Left = 470, Top = 93, Width = 140, Height = 28, BackColor = Color.FromArgb(2, 132, 199), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnRemover = new Button { Text = "Remover Item", Left = 620, Top = 93, Width = 140, Height = 28, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnFinalizar = new Button { Text = "Finalizar Venda", Left = 20, Top = 388, Width = 200, Height = 40, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10.5f, FontStyle.Bold) };

            btnAdicionar.Click += BtnAdicionar_Click;
            btnRemover.Click += BtnRemover_Click;
            btnFinalizar.Click += BtnFinalizar_Click;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Cliente (Opcional):", Left = 20, Top = 15, AutoSize = true }, cmbCliente,
                new Label { Text = "Forma de Pagamento *:", Left = 320, Top = 15, AutoSize = true }, cmbPagamento,
                new Label { Text = "Produto *:", Left = 20, Top = 75, AutoSize = true }, cmbProduto,
                new Label { Text = "Qtd *:", Left = 375, Top = 75, AutoSize = true }, numQtd,
                btnAdicionar, btnRemover, dgvCarrinho, btnFinalizar, lblTotal
            });

            CarregarCombos();
            AtualizarCarrinho();
        }

        private void CarregarCombos()
        {
            var clientes = new List<Cliente> { new Cliente { IdCliente = 0, Nome = "Consumidor Balcão (Não identificado)" } };
            clientes.AddRange(_cliDao.Listar());
            cmbCliente.DataSource = clientes;
            cmbCliente.DisplayMember = "Nome";
            cmbCliente.ValueMember = "IdCliente";

            cmbProduto.DataSource = _prodDao.Listar();
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "IdProduto";
        }

        private void BtnAdicionar_Click(object? sender, EventArgs e)
        {
            if (cmbProduto.SelectedItem is not Produto prod) return;

            int qtd = (int)numQtd.Value;
            var existente = _carrinho.FirstOrDefault(i => i.IdProduto == prod.IdProduto);
            int qtdTotalNoCarrinho = (existente?.Quantidade ?? 0) + qtd;

            if (prod.QuantidadeEstoque < qtdTotalNoCarrinho)
            {
                MessageBox.Show($"Estoque insuficiente para '{prod.Nome}'. Disponível: {prod.QuantidadeEstoque}.", "Estoque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existente != null)
            {
                existente.Quantidade += qtd;
            }
            else
            {
                _carrinho.Add(new ItemVenda
                {
                    IdProduto = prod.IdProduto,
                    NomeProduto = prod.Nome,
                    Quantidade = qtd,
                    PrecoUnitario = prod.PrecoVenda
                });
            }

            numQtd.Value = 1;
            AtualizarCarrinho();
        }

        private void BtnRemover_Click(object? sender, EventArgs e)
        {
            if (dgvCarrinho.CurrentRow?.DataBoundItem is ItemVenda item)
            {
                _carrinho.Remove(item);
                AtualizarCarrinho();
            }
        }

        private void AtualizarCarrinho()
        {
            dgvCarrinho.DataSource = null;
            dgvCarrinho.DataSource = _carrinho.ToList();
            if (dgvCarrinho.Columns["IdItemVenda"] != null) dgvCarrinho.Columns["IdItemVenda"].Visible = false;
            if (dgvCarrinho.Columns["IdVenda"] != null) dgvCarrinho.Columns["IdVenda"].Visible = false;

            decimal total = _carrinho.Sum(i => i.Subtotal);
            lblTotal.Text = $"Total: {total:C2}";
        }

        private void BtnFinalizar_Click(object? sender, EventArgs e)
        {
            if (_carrinho.Count == 0)
            {
                MessageBox.Show("Adicione pelo menos um produto antes de finalizar a venda.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int idCli = cmbCliente.SelectedValue is int id ? id : 0;
                var venda = new Venda
                {
                    IdCliente = idCli > 0 ? idCli : null,
                    IdUsuario = _usuarioLogado.IdUsuario,
                    FormaPagamento = cmbPagamento.SelectedItem?.ToString() ?? "Dinheiro",
                    ValorTotal = _carrinho.Sum(i => i.Subtotal),
                    Itens = _carrinho
                };

                int idVenda = _vendaDao.RegistrarVenda(venda);
                MessageBox.Show($"Venda #{idVenda} registada com sucesso! Estoque atualizado automaticamente.", "Venda Concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao finalizar venda: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}