using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmCategorias : Form
    {
        private readonly CategoriaDAO _dao = new();
        private int _idSelecionado = 0;

        private TextBox txtNome = new() { Left = 20, Top = 35, Width = 240 };
        private TextBox txtDescricao = new() { Left = 280, Top = 35, Width = 360 };
        private DataGridView dgv = new() { Left = 20, Top = 130, Width = 620, Height = 240, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmCategorias()
        {
            Text = "Cadastro de Categorias";
            Size = new Size(680, 430);
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Nome da Categoria *:", Left = 20, Top = 15, AutoSize = true }, txtNome,
                new Label { Text = "Descrição:", Left = 280, Top = 15, AutoSize = true }, txtDescricao,
                dgv
            });

            var btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 80, Width = 110, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnExcluir = new Button { Text = "Excluir", Left = 140, Top = 80, Width = 110, Height = 32, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnLimpar = new Button { Text = "Limpar", Left = 260, Top = 80, Width = 110, Height = 32 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => { _idSelecionado = 0; txtNome.Clear(); txtDescricao.Clear(); };
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Categoria c)
                {
                    _idSelecionado = c.IdCategoria;
                    txtNome.Text = c.Nome;
                    txtDescricao.Text = c.Descricao;
                }
            };

            Controls.AddRange(new Control[] { btnSalvar, btnExcluir, btnLimpar });
            dgv.DataSource = _dao.ListarTodas();
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("O nome da categoria é obrigatório.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var cat = new Categoria { IdCategoria = _idSelecionado, Nome = txtNome.Text.Trim(), Descricao = txtDescricao.Text.Trim() };
                if (_idSelecionado == 0) _dao.Inserir(cat);
                else _dao.Atualizar(cat);

                _idSelecionado = 0; txtNome.Clear(); txtDescricao.Clear();
                dgv.DataSource = _dao.ListarTodas();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == 0) return;
            try
            {
                _dao.Excluir(_idSelecionado);
                _idSelecionado = 0; txtNome.Clear(); txtDescricao.Clear();
                dgv.DataSource = _dao.ListarTodas();
            }
            catch (Exception ex) { MessageBox.Show($"Não é possível excluir categoria em uso: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}