using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmUsuarios : Form
    {
        private readonly UsuarioDAO _dao = new();
        private int _idSelecionado = 0;

        private TextBox txtNome = new() { Left = 20, Top = 35, Width = 220 };
        private TextBox txtLogin = new() { Left = 255, Top = 35, Width = 140 };
        private TextBox txtSenha = new() { Left = 410, Top = 35, Width = 140, PasswordChar = '●' };
        private ComboBox cmbPerfil = new() { Left = 565, Top = 35, Width = 140, DropDownStyle = ComboBoxStyle.DropDownList };
        private CheckBox chkAtivo = new() { Text = "Ativo", Left = 20, Top = 80, Checked = true, AutoSize = true };
        private DataGridView dgv = new() { Left = 20, Top = 160, Width = 685, Height = 240, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmUsuarios()
        {
            Text = "Gerenciamento de Usuários";
            Size = new Size(740, 460);
            StartPosition = FormStartPosition.CenterParent;

            cmbPerfil.Items.AddRange(new object[] { "Administrador", "Vendedor", "Estoquista" });
            cmbPerfil.SelectedIndex = 1;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Nome Completo *:", Left = 20, Top = 15, AutoSize = true }, txtNome,
                new Label { Text = "Login *:", Left = 255, Top = 15, AutoSize = true }, txtLogin,
                new Label { Text = "Senha *:", Left = 410, Top = 15, AutoSize = true }, txtSenha,
                new Label { Text = "Perfil *:", Left = 565, Top = 15, AutoSize = true }, cmbPerfil,
                chkAtivo, dgv
            });

            var btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 115, Width = 110, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnExcluir = new Button { Text = "Excluir", Left = 140, Top = 115, Width = 110, Height = 32, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnLimpar = new Button { Text = "Limpar", Left = 260, Top = 115, Width = 110, Height = 32 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Usuario u)
                {
                    _idSelecionado = u.IdUsuario;
                    txtNome.Text = u.Nome;
                    txtLogin.Text = u.Login;
                    txtSenha.Clear();
                    cmbPerfil.SelectedItem = u.Perfil;
                    chkAtivo.Checked = u.Ativo;
                }
            };

            Controls.AddRange(new Control[] { btnSalvar, btnExcluir, btnLimpar });
            CarregarDados();
        }

        private void CarregarDados()
        {
            dgv.DataSource = _dao.ListarTodos();
            if (dgv.Columns["Senha"] != null) dgv.Columns["Senha"].Visible = false;
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtLogin.Text) || (_idSelecionado == 0 && string.IsNullOrWhiteSpace(txtSenha.Text)))
            {
                MessageBox.Show("Preencha nome, login e senha.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var u = new Usuario
                {
                    IdUsuario = _idSelecionado,
                    Nome = txtNome.Text.Trim(),
                    Login = txtLogin.Text.Trim(),
                    Senha = txtSenha.Text.Trim(),
                    Perfil = cmbPerfil.SelectedItem?.ToString() ?? "Vendedor",
                    Ativo = chkAtivo.Checked
                };

                if (_idSelecionado == 0) _dao.Inserir(u);
                else _dao.Atualizar(u);

                LimparCampos();
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar usuário: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == 0) return;
            try { _dao.Excluir(_idSelecionado); LimparCampos(); CarregarDados(); }
            catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LimparCampos()
        {
            _idSelecionado = 0;
            txtNome.Clear(); txtLogin.Clear(); txtSenha.Clear();
            cmbPerfil.SelectedIndex = 1; chkAtivo.Checked = true;
        }
    }
}