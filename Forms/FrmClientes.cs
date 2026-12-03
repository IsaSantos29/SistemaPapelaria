using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmClientes : Form
    {
        private readonly ClienteDAO _dao = new();
        private int _idSelecionado = 0;

        private TextBox txtNome = new() { Left = 20, Top = 35, Width = 260 };
        private TextBox txtCpf = new() { Left = 300, Top = 35, Width = 150 };
        private TextBox txtTelefone = new() { Left = 470, Top = 35, Width = 150 };
        private TextBox txtEmail = new() { Left = 20, Top = 85, Width = 260 };
        private TextBox txtEndereco = new() { Left = 300, Top = 85, Width = 320 };
        private TextBox txtBusca = new() { Left = 20, Top = 185, Width = 350, PlaceholderText = "Pesquisar por nome ou CPF..." };
        private DataGridView dgv = new() { Left = 20, Top = 220, Width = 740, Height = 250, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmClientes()
        {
            Text = "Cadastro de Clientes";
            Size = new Size(800, 530);
            StartPosition = FormStartPosition.CenterParent;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Nome *:", Left = 20, Top = 15, AutoSize = true }, txtNome,
                new Label { Text = "CPF *:", Left = 300, Top = 15, AutoSize = true }, txtCpf,
                new Label { Text = "Telefone:", Left = 470, Top = 15, AutoSize = true }, txtTelefone,
                new Label { Text = "E-mail:", Left = 20, Top = 65, AutoSize = true }, txtEmail,
                new Label { Text = "Endereço:", Left = 300, Top = 65, AutoSize = true }, txtEndereco,
                txtBusca, dgv
            });

            var btnSalvar = new Button { Text = "Salvar", Left = 20, Top = 130, Width = 110, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnExcluir = new Button { Text = "Excluir", Left = 140, Top = 130, Width = 110, Height = 32, BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnLimpar = new Button { Text = "Limpar", Left = 260, Top = 130, Width = 110, Height = 32 };
            var btnBuscar = new Button { Text = "Pesquisar", Left = 380, Top = 183, Width = 110, Height = 26 };

            btnSalvar.Click += BtnSalvar_Click;
            btnExcluir.Click += BtnExcluir_Click;
            btnLimpar.Click += (s, e) => LimparCampos();
            btnBuscar.Click += (s, e) => CarregarDados(txtBusca.Text.Trim());
            txtBusca.TextChanged += (s, e) => CarregarDados(txtBusca.Text.Trim());
            dgv.CellClick += Dgv_CellClick;

            Controls.AddRange(new Control[] { btnSalvar, btnExcluir, btnLimpar, btnBuscar });
            CarregarDados();
        }

        private void CarregarDados(string filtro = "")
        {
            try { dgv.DataSource = _dao.Listar(filtro); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnSalvar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtCpf.Text))
            {
                MessageBox.Show("Nome e CPF são obrigatórios.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var c = new Cliente
                {
                    IdCliente = _idSelecionado,
                    Nome = txtNome.Text.Trim(),
                    Cpf = txtCpf.Text.Trim(),
                    Telefone = txtTelefone.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Endereco = txtEndereco.Text.Trim()
                };

                if (_idSelecionado == 0) _dao.Inserir(c);
                else _dao.Atualizar(c);

                MessageBox.Show("Cliente salvo com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimparCampos();
                CarregarDados();
            }
            catch (Exception ex) { MessageBox.Show($"Erro ao salvar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnExcluir_Click(object? sender, EventArgs e)
        {
            if (_idSelecionado == 0) return;
            if (MessageBox.Show("Deseja excluir este cliente?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try { _dao.Excluir(_idSelecionado); LimparCampos(); CarregarDados(); }
                catch (Exception ex) { MessageBox.Show($"Erro ao excluir: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgv.Rows[e.RowIndex].DataBoundItem is Cliente c)
            {
                _idSelecionado = c.IdCliente;
                txtNome.Text = c.Nome;
                txtCpf.Text = c.Cpf;
                txtTelefone.Text = c.Telefone;
                txtEmail.Text = c.Email;
                txtEndereco.Text = c.Endereco;
            }
        }

        private void LimparCampos()
        {
            _idSelecionado = 0;
            txtNome.Clear(); txtCpf.Clear(); txtTelefone.Clear(); txtEmail.Clear(); txtEndereco.Clear();
        }
    }
}