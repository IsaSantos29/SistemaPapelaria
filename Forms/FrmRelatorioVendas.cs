using System.Text;
using SistemaPapelaria.DAO;
using SistemaPapelaria.Model;

namespace SistemaPapelaria.Forms
{
    public class FrmRelatorioVendas : Form
    {
        private readonly VendaDAO _dao = new();
        private List<Venda> _vendasAtuais = new();

        private DateTimePicker dtpInicio = new() { Left = 20, Top = 35, Width = 140, Format = DateTimePickerFormat.Short };
        private DateTimePicker dtpFim = new() { Left = 175, Top = 35, Width = 140, Format = DateTimePickerFormat.Short };
        private Label lblResumo = new() { Left = 20, Top = 395, Width = 450, Font = new Font("Segoe UI", 11, FontStyle.Bold), ForeColor = Color.FromArgb(20, 61, 89) };
        private DataGridView dgv = new() { Left = 20, Top = 80, Width = 740, Height = 300, ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };

        public FrmRelatorioVendas()
        {
            Text = "Histórico e Relatório de Vendas";
            Size = new Size(800, 480);
            StartPosition = FormStartPosition.CenterParent;

            dtpInicio.Value = DateTime.Today.AddDays(-30);
            dtpFim.Value = DateTime.Today;

            var btnFiltrar = new Button { Text = "Filtrar Período", Left = 330, Top = 33, Width = 120, Height = 27, BackColor = Color.FromArgb(20, 61, 89), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            var btnTodas = new Button { Text = "Mostrar Todas", Left = 460, Top = 33, Width = 120, Height = 27 };
            var btnExportar = new Button { Text = "Exportar CSV / Excel", Left = 600, Top = 390, Width = 160, Height = 32, BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

            btnFiltrar.Click += (s, e) => CarregarVendas(dtpInicio.Value, dtpFim.Value);
            btnTodas.Click += (s, e) => CarregarVendas();
            btnExportar.Click += BtnExportar_Click;

            Controls.AddRange(new Control[]
            {
                new Label { Text = "Data Inicial:", Left = 20, Top = 15, AutoSize = true }, dtpInicio,
                new Label { Text = "Data Final:", Left = 175, Top = 15, AutoSize = true }, dtpFim,
                btnFiltrar, btnTodas, dgv, lblResumo, btnExportar
            });

            CarregarVendas();
        }

        private void CarregarVendas(DateTime? inicio = null, DateTime? fim = null)
        {
            _vendasAtuais = _dao.ListarHistorico(inicio, fim);
            dgv.DataSource = _vendasAtuais;
            if (dgv.Columns["IdCliente"] != null) dgv.Columns["IdCliente"].Visible = false;
            if (dgv.Columns["IdUsuario"] != null) dgv.Columns["IdUsuario"].Visible = false;

            decimal faturamento = _vendasAtuais.Sum(v => v.ValorTotal);
            lblResumo.Text = $"Total de Vendas: {_vendasAtuais.Count}   |   Faturamento Total: {faturamento:C2}";
        }

        private void BtnExportar_Click(object? sender, EventArgs e)
        {
            if (_vendasAtuais.Count == 0) return;
            using var sfd = new SaveFileDialog { Filter = "Arquivo CSV (*.csv)|*.csv", FileName = $"Relatorio_Vendas_{DateTime.Now:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("ID Venda;Data;Cliente;Operador;Forma Pagamento;Valor Total");
                foreach (var v in _vendasAtuais)
                    sb.AppendLine($"{v.IdVenda};{v.DataVenda:dd/MM/yyyy HH:mm};{v.NomeCliente};{v.NomeUsuario};{v.FormaPagamento};{v.ValorTotal:F2}");

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Relatório exportado com sucesso!", "Exportação", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}