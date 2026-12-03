using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmPrincipal : Form
    {
        private readonly Usuario _usuarioLogado;
        private Label lblTotalProdutos = new();
        private Label lblEstoqueBaixo = new();
        private Label lblTotalClientes = new();
        private Label lblTotalVendas = new();

        public FrmPrincipal(Usuario usuario)
        {
            _usuarioLogado = usuario;
            Text = $"Gerenciador de Papelaria | Logado como: {_usuarioLogado.Nome} ({_usuarioLogado.Perfil})";
            Size = new Size(960, 600);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(245, 247, 250);

            ConfigurarLayout();
            CarregarIndicadores();
        }

        private void ConfigurarLayout()
        {
            var painelTopo = new Panel { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(20, 61, 89) };
            var lblLogo = new Label { Text = "SISTEMA GERENCIADOR DE PAPELARIA", ForeColor = Color.White, Font = new Font("Segoe UI", 14, FontStyle.Bold), Left = 20, Top = 18, AutoSize = true };
            var lblUser = new Label { Text = $"Operador: {_usuarioLogado.Nome} [{_usuarioLogado.Perfil}]", ForeColor = Color.LightGray, Font = new Font("Segoe UI", 9), Left = 680, Top = 23, AutoSize = true };
            painelTopo.Controls.AddRange(new Control[] { lblLogo, lblUser });

            var painelMenu = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = Color.FromArgb(30, 41, 59) };
            int y = 20;

            Button CriarBotaoMenu(string texto, Action acao, bool habilitado = true)
            {
                var btn = new Button
                {
                    Text = texto,
                    Left = 15,
                    Top = y,
                    Width = 190,
                    Height = 40,
                    BackColor = habilitado ? Color.FromArgb(51, 65, 85) : Color.FromArgb(71, 85, 105),
                    ForeColor = habilitado ? Color.White : Color.Gray,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Enabled = habilitado
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => { acao(); CarregarIndicadores(); };
                y += 48;
                return btn;
            }

            bool isAdmin = _usuarioLogado.Perfil == "Administrador";

            painelMenu.Controls.Add(CriarBotaoMenu("🛒  Nova Venda (PDV)", () => new FrmVendas(_usuarioLogado).ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("📦  Produtos", () => new FrmProdutos().ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("📊  Controle de Estoque", () => new FrmEstoque(_usuarioLogado).ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("👥  Clientes", () => new FrmClientes().ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("🚚  Fornecedores", () => new FrmFornecedores().ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("🏷️  Categorias", () => new FrmCategorias().ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("📈  Histórico / Relatórios", () => new FrmRelatorioVendas().ShowDialog()));
            painelMenu.Controls.Add(CriarBotaoMenu("🔐  Usuários (Admin)", () => new FrmUsuarios().ShowDialog(), isAdmin));

            var btnSair = new Button { Text = "Sair / Trocar Usuário", Left = 15, Top = 490, Width = 190, Height = 36, BackColor = Color.Firebrick, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSair.Click += (s, e) => Application.Restart();
            painelMenu.Controls.Add(btnSair);

            // Cards do Dashboard
            var lblDash = new Label { Text = "Resumo Operacional (Dashboard)", Left = 250, Top = 90, AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.FromArgb(30, 41, 59) };

            Panel CriarCard(string titulo, Label lblValor, int left, Color corBorda)
            {
                var card = new Panel { Left = left, Top = 135, Width = 160, Height = 105, BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
                var faixa = new Panel { Dock = DockStyle.Top, Height = 6, BackColor = corBorda };
                var lblTit = new Label { Text = titulo, Left = 10, Top = 16, Width = 140, Font = new Font("Segoe UI", 9, FontStyle.Bold), ForeColor = Color.DimGray };
                lblValor.Left = 10; lblValor.Top = 48; lblValor.Width = 140; lblValor.Height = 35;
                lblValor.Font = new Font("Segoe UI", 16, FontStyle.Bold); lblValor.ForeColor = corBorda;
                card.Controls.AddRange(new Control[] { faixa, lblTit, lblValor });
                return card;
            }

            Controls.Add(CriarCard("Produtos Ativos", lblTotalProdutos, 250, Color.FromArgb(2, 132, 199)));
            Controls.Add(CriarCard("Estoque Baixo", lblEstoqueBaixo, 425, Color.Crimson));
            Controls.Add(CriarCard("Clientes", lblTotalClientes, 600, Color.SeaGreen));
            Controls.Add(CriarCard("Vendas Realizadas", lblTotalVendas, 775, Color.DarkOrange));
            Controls.AddRange(new Control[] { lblDash, painelMenu, painelTopo });
        }

        private void CarregarIndicadores()
        {
            try
            {
                var prodDao = new ProdutoDAO();
                var cliDao = new ClienteDAO();
                var vendaDao = new VendaDAO();

                lblTotalProdutos.Text = prodDao.Listar().Count.ToString();
                lblEstoqueBaixo.Text = prodDao.Listar(apenasEstoqueBaixo: true).Count.ToString();
                lblTotalClientes.Text = cliDao.Listar().Count.ToString();
                lblTotalVendas.Text = vendaDao.ListarHistorico().Count.ToString();
            }
            catch { /* Silencia caso o banco ainda esteja a inicializar */ }
        }
    }
}