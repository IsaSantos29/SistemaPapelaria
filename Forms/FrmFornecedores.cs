using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmFornecedores : Form
    {
        private readonly FornecedorDAO _dao = new();
        private int _idSelecionado = 0;

        private TextBox txtRazao = new() { Left = 20, Top = 35, Width = 280 };
        private TextBox txtCnpj = new() { Left = 320, Top = 35, Width = 170 };
        private TextBox txtTelefone = new() { Left = 510, Top = 35, Width = 150 };
        private TextBox txtEmail = new() { Left = 20, Top = 85, Width = 280 };
        private TextBox txtCidade = new() { Left = 320, Top = 85, Width = 200 };
        private DataGridView dgv = new() { Left = 20, Top = 180, Width = 740, Height = 260, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmFornecedores()
        {
            Text = "Cadastro de Fornecedores";
            Size = new Size(800, 500);
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Razão Social *:", Left = 20, Top = 15, AutoSize = true }, txtRazao,
                new Label { Text = "CNPJ *:", Left = 320, Top = 15, AutoSize = true }, txtCnpj,
                new Label { Text = "Telefone:", Left = 510, Top = 15, AutoSize = true }, txtTelefone,
                new Label { Text = "E-mail:", Left = 20, Top = 65, AutoSize = true }, txtEmail,
                new Label { Text = "Cidade:", Left = 320, Top = 65, AutoSize = true }, txtCidade,
                dgv
            });

            var btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 130, Width = 110, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnExcluir = new Button { Text = "Excluir", Left = 140, Top = 130, Width = 110, Height = 32, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnLimpar = new Button { Text = "Limpar", Left = 260, Top = 130, Width = 110, Height = 32 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            dgv.CellClick += Dgv_CellClick;

            Controls.AddRange(new Control[] { btnSalvar, btnExcluir, btnLimpar });
            CarregarDados();
        }

        private void CarregarDados() => dgv.DataSource = _dao.ListarTodos();

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRazao.Text) || string.IsNullOrWhiteSpace(txtCnpj.Text))
            {
                MessageBox.Show("Razão Social e CNPJ são obrigatórios.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var f = new Fornecedor
                {
                    IdFornecedor = _idSelecionado,
                    RazaoSocial = txtRazao.Text.Trim(),
                    Cnpj = txtCnpj.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Cidade = txtCidade.Text.Trim()
                };

                if (_idSelecionado == 0) _dao.Inserir(f);
                else _dao.Atualizar(f);

                MessageBox.Show("Fornecedor salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == 0) return;
            if (MessageBox.Show("Deseja excluir este fornecedor?", "Confirmação", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                try { _dao.Excluir(_idSelecionado); LimparCampos(); CarregarDados(); }
                catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Fornecedor f)
            {
                _idSelecionado = f.IdFornecedor;
                txtRazao.Text = f.RazaoSocial;
                txtCnpj.Text = f.Cnpj;
                txtTelefone.Text = f.Telefone;
                txtEmail.Text = f.Email;
                txtCidade.Text = f.Cidade;
            }
        }

        private void LimparCampos()
        {
            _idSelecionado = 0;
            txtRazao.Clear(); txtCnpj.Clear(); txtTelefone.Clear(); txtEmail.Clear(); txtCidade.Clear();
        }
    }
}