using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmEstoque : Form
    {
        private readonly ProdutoDAO _dao = new();
        private readonly Usuario _usuarioLogado;

        private ComboBox cmbProduto = new() { Left = 20, Top = 35, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
        private ComboBox cmbTipo = new() { Left = 335, Top = 35, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numQtd = new() { Left = 470, Top = 35, Width = 90, Minimum = 1, Maximum = 99999, Value = 1 };
        private TextBox txtMotivo = new() { Left = 20, Top = 85, Width = 435, PlaceholderText = "Ex.: Reposição de fornecedor, ajuste de inventário..." };
        private CheckBox chkEstoqueBaixo = new() { Text = "Mostrar apenas produtos com estoque baixo", Left = 20, Top = 140, AutoSize = true, Font = new Font("Segoe UI", 9.5f, FontStyle.Bold), ForeColor = Color.Crimson };
        private DataGridView dgv = new() { Left = 20, Top = 175, Width = 740, Height = 270, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmEstoque(Usuario usuario)
        {
            _usuarioLogado = usuario;
            Text = "Controle e Movimentação de Estoque";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;

            cmbTipo.Items.AddRange(new object[] { "ENTRADA", "SAIDA" });
            cmbTipo.SelectedIndex = 0;

            var btnMovimentar = new Button { Text = "Registrar Movimentação", Left = 470, Top = 82, Width = 180, Height = 30, BackColor = Color.FromArgb(20, 61, 89), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnMovimentar.Click += BtnMovimentar_Click;
            chkEstoqueBaixo.CheckedChanged += (s, e) => CarregarTabela();

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Produto *:", Left = 20, Top = 15, AutoSize = true }, cmbProduto,
                new Label { Text = "Tipo *:", Left = 335, Top = 15, AutoSize = true }, cmbTipo,
                new Label { Text = "Quantidade *:", Left = 470, Top = 15, AutoSize = true }, numQtd,
                new Label { Text = "Motivo da Movimentação *:", Left = 20, Top = 65, AutoSize = true }, txtMotivo,
                btnMovimentar, chkEstoqueBaixo, dgv
            });

            CarregarProdutosCombo();
            CarregarTabela();
        }

        private void CarregarProdutosCombo()
        {
            var prods = _dao.Listar();
            cmbProduto.DataSource = prods;
            cmbProduto.DisplayMember = "Nome";
            cmbProduto.ValueMember = "IdProduto";
        }

        private void CarregarTabela()
        {
            dgv.DataSource = _dao.Listar(apenasEstoqueBaixo: chkEstoqueBaixo.Checked);
            if (dgv.Columns["Ativo"] != null) dgv.Columns["Ativo"].Visible = false;
            if (dgv.Columns["IdCategoria"] != null) dgv.Columns["IdCategoria"].Visible = false;
        }

        private void BtnMovimentar_Click(object? sender, EventArgs e)
        {
            if (cmbProduto.SelectedItem is not Produto prod || string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("Selecione o produto e informe o motivo da movimentação.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tipo = cmbTipo.SelectedItem?.ToString() ?? "ENTRADA";
            int qtd = (int)numQtd.Value;

            if (tipo == "SAIDA" && prod.QuantidadeEstoque < qtd)
            {
                MessageBox.Show($"Estoque insuficiente. Saldo atual: {prod.QuantidadeEstoque}.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _dao.MovimentarEstoque(prod.IdProduto, _usuarioLogado.IdUsuario, tipo, qtd, txtMotivo.Text.Trim());
                MessageBox.Show("Movimentação registrada com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMotivo.Clear();
                numQtd.Value = 1;
                CarregarProdutosCombo();
                CarregarTabela();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao movimentar estoque: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}