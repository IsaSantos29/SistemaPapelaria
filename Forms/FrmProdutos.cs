using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmProdutos : Form
    {
        private readonly ProdutoDAO _prodDao = new();
        private readonly CategoriaDAO _catDao = new();
        private int _idSelecionado = 0;

        private TextBox txtNome = new() { Left = 20, Top = 35, Width = 250 };
        private TextBox txtCodigo = new() { Left = 285, Top = 35, Width = 140 };
        private ComboBox cmbCategoria = new() { Left = 440, Top = 35, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private NumericUpDown numCusto = new() { Left = 20, Top = 85, Width = 110, DecimalPlaces = 2, Maximum = 99999 };
        private NumericUpDown numVenda = new() { Left = 145, Top = 85, Width = 110, DecimalPlaces = 2, Maximum = 99999 };
        private NumericUpDown numEstoqueInicial = new() { Left = 270, Top = 85, Width = 100, Maximum = 99999 };
        private NumericUpDown numEstoqueMinimo = new() { Left = 385, Top = 85, Width = 100, Value = 5, Maximum = 99999 };

        private TextBox txtBusca = new() { Left = 20, Top = 185, Width = 260, PlaceholderText = "Pesquisar produto ou código..." };
        private ComboBox cmbFiltroCategoria = new() { Left = 295, Top = 185, Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };
        private DataGridView dgv = new() { Left = 20, Top = 220, Width = 800, Height = 260, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmProdutos()
        {
            Text = "Cadastro e Pesquisa de Produtos";
            Size = new Size(855, 540);
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Nome do Produto *:", Left = 20, Top = 15, AutoSize = true }, txtNome,
                new Label { Text = "Código de Barras:", Left = 285, Top = 15, AutoSize = true }, txtCodigo,
                new Label { Text = "Categoria *:", Left = 440, Top = 15, AutoSize = true }, cmbCategoria,
                new Label { Text = "Preço Custo *:", Left = 20, Top = 65, AutoSize = true }, numCusto,
                new Label { Text = "Preço Venda *:", Left = 145, Top = 65, AutoSize = true }, numVenda,
                new Label { Text = "Qtd. Inicial:", Left = 270, Top = 65, AutoSize = true }, numEstoqueInicial,
                new Label { Text = "Estoque Mín.:", Left = 385, Top = 65, AutoSize = true }, numEstoqueMinimo,
                txtBusca, cmbFiltroCategoria, dgv
            });

            var btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 130, Width = 110, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnExcluir = new Button { Text = "Excluir", Left = 140, Top = 130, Width = 110, Height = 32, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnLimpar = new Button { Text = "Limpar", Left = 260, Top = 130, Width = 110, Height = 32 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            txtBusca.TextChanged += (s, e) => Filtrar();
            cmbFiltroCategoria.SelectedIndexChanged += (s, e) => Filtrar();
            dgv.CellClick += Dgv_CellClick;

            Controls.AddRange(new Control[] { btnSalvar, btnExcluir, btnLimpar });
            CarregarCategorias();
            Filtrar();
        }

        private void CarregarCategorias()
        {
            var cats = _catDao.ListarTodas();
            cmbCategoria.DataSource = new List<Categoria>(cats);
            cmbCategoria.DisplayMember = "Nome";
            cmbCategoria.ValueMember = "IdCategoria";

            var filtroCats = new List<Categoria> { new Categoria { IdCategoria = 0, Nome = "Todas as Categorias" } };
            filtroCats.AddRange(cats);
            cmbFiltroCategoria.DataSource = filtroCats;
            cmbFiltroCategoria.DisplayMember = "Nome";
            cmbFiltroCategoria.ValueMember = "IdCategoria";
        }

        private void Filtrar()
        {
            int idCat = cmbFiltroCategoria.SelectedValue is int id ? id : 0;
            dgv.DataSource = _prodDao.Listar(txtBusca.Text.Trim(), idCat);
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || cmbCategoria.SelectedValue == null)
            {
                MessageBox.Show("Preencha o nome e selecione uma categoria.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var p = new Produto
                {
                    IdProduto = _idSelecionado,
                    Nome = txtNome.Text.Trim(),
                    CodigoBarras = txtCodigo.Text.Trim(),
                    IdCategoria = (int)cmbCategoria.SelectedValue,
                    PrecoCusto = numCusto.Value,
                    PrecoVenda = numVenda.Value,
                    QuantidadeEstoque = (int)numEstoqueInicial.Value,
                    EstoqueMinimo = (int)numEstoqueMinimo.Value
                };

                if (_idSelecionado == 0) _prodDao.Inserir(p);
                else _prodDao.Atualizar(p);

                MessageBox.Show("Produto salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                Filtrar();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar produto: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == 0) return;
            if (MessageBox.Show("Deseja inativar/excluir este produto?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _prodDao.Excluir(_idSelecionado);
                LimparCampos();
                Filtrar();
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Produto p)
            {
                _idSelecionado = p.IdProduto;
                txtNome.Text = p.Nome;
                txtCodigo.Text = p.CodigoBarras;
                cmbCategoria.SelectedValue = p.IdCategoria;
                numCusto.Value = p.PrecoCusto;
                numVenda.Value = p.PrecoVenda;
                numEstoqueInicial.Value = p.QuantidadeEstoque;
                numEstoqueInicial.Enabled = false; // Saldo existente é alterado pela tela de Estoque
                numEstoqueMinimo.Value = p.EstoqueMinimo;
            }
        }

        private void LimparCampos()
        {
            _idSelecionado = 0;
            txtNome.Clear(); txtCodigo.Clear();
            numCusto.Value = 0; numVenda.Value = 0;
            numEstoqueInicial.Value = 0; numEstoqueInicial.Enabled = true;
            numEstoqueMinimo.Value = 5;
        }
    }
}