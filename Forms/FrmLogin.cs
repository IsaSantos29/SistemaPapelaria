using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmLogin : Form
    {
        private TextBox txtLogin = new() { Left = 40, Top = 85, Width = 280, Font = new Font("Segoe UI", 10) };
        private TextBox txtSenha = new() { Left = 40, Top = 145, Width = 280, PasswordChar = '●', Font = new Font("Segoe UI", 10) };
        private Button btnEntrar = new() { Text = "Entrar no Sistema", Left = 40, Top = 195, Width = 280, Height = 38, BackColor = Color.FromArgb(20, 61, 89), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        public FrmLogin()
        {
            Text = "Login - Sistema Gerenciador de Papelaria";
            Size = new Size(375, 300);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.White;

            var lblTitulo = new Label { Text = "Papelaria System", Left = 40, Top = 20, Width = 280, Font = new Font("Segoe UI", 15, FontStyle.Bold), ForeColor = Color.FromArgb(20, 61, 89) };
            var lblLogin = new Label { Text = "Usuário:", Left = 40, Top = 63, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            var lblSenha = new Label { Text = "Senha:", Left = 40, Top = 123, Width = 200, Font = new Font("Segoe UI", 9, FontStyle.Bold) };

            btnEntrar.Click += BtnEntrar_Click;
            AcceptButton = btnEntrar;

            Controls.AddRange(new Control[] { lblTitulo, lblLogin, txtLogin, lblSenha, txtSenha, btnEntrar });
        }

        private void BtnEntrar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtSenha.Text))
            {
                MessageBox.Show("Preencha o usuário e a senha.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var dao = new UsuarioDAO();
                Usuario? user = dao.Autenticar(txtLogin.Text.Trim(), txtSenha.Text.Trim());

                if (user != null)
                {
                    Hide();
                    var frmPrincipal = new FrmPrincipal(user);
                    frmPrincipal.FormClosed += (s, args) => Close();
                    frmPrincipal.Show();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha inválidos (ou conta inativa).", "Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao conectar ao banco de dados:\n{ex.Message}", "Erro de Conexão", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}