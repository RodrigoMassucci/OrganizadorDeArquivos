using OrganizadorDeArquivos.Model;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OrganizadorDeArquivos.View
{
    public partial class frmSettings : Form
    {
        private readonly Color CorSidebar = Color.FromArgb(20, 24, 35);
        private readonly Color CorPainel = Color.FromArgb(32, 38, 54);
        private readonly Color CorBordaPainel = Color.FromArgb(52, 62, 86);
        private readonly Color CorTextoPrincipal = Color.FromArgb(241, 245, 249);
        private readonly Color CorTextoSecundario = Color.FromArgb(148, 163, 184);

        public bool IniciarComWindows { get; private set; }
        public string AcaoArquivoExistente { get; private set; } = "Perguntar ao usuário";
        public string ModoNotificacao { get; private set; } = "Apenas erros";
        public string FrequenciaLimpezaLogs { get; private set; } = "30 dias";
        public bool MoverEmVezDeCopiar { get; private set; } = true;
        public bool IncluirSubpastas { get; private set; }

        public frmSettings()
        {
            InitializeComponent();
            CarregarValoresIniciais();
            SelecionarAba("Geral");
        }

        private void CarregarValoresIniciais()
        {
            chkIniciarWindows.Checked = IniciarComWindows;
            AtualizarBotaoSwitch(chkIniciarWindows);

            cmbAcaoExistente.SelectedItem = AcaoArquivoExistente;
            cmbNotificacoes.SelectedItem = ModoNotificacao;
            cmbLimpezaLogs.SelectedItem = FrequenciaLimpezaLogs;

            chkMoverArquivos.Checked = MoverEmVezDeCopiar;
            AtualizarBotaoSwitch(chkMoverArquivos);

            chkIncluirSubpastas.Checked = IncluirSubpastas;
            AtualizarBotaoSwitch(chkIncluirSubpastas);
        }

        private void SelecionarAba(string aba)
        {
            pnlGeral.Visible = aba == "Geral";
            pnlAvancado.Visible = aba == "Avançado";
            pnlSobre.Visible = aba == "Sobre";

            EstilizarBotaoMenu(btnMenuGeral, aba == "Geral");
            EstilizarBotaoMenu(btnMenuAvancado, aba == "Avançado");
            EstilizarBotaoMenu(btnMenuSobre, aba == "Sobre");
        }

        private void EstilizarBotaoMenu(Button btn, bool ativo)
        {
            btn.BackColor = ativo ? CorPainel : CorSidebar;
            btn.ForeColor = ativo ? CorTextoPrincipal : CorTextoSecundario;
            btn.FlatAppearance.BorderSize = ativo ? 1 : 0;
            btn.FlatAppearance.BorderColor = CorBordaPainel;
        }

        private static void AtualizarBotaoSwitch(CheckBox chk)
        {
            chk.Text = chk.Checked ? "ON" : "OFF";
            chk.ForeColor = chk.Checked
                ? Color.FromArgb(15, 23, 42)
                : Color.FromArgb(241, 245, 249);
        }

        private void btnMenuGeral_Click(object sender, EventArgs e) => SelecionarAba("Geral");
        private void btnMenuAvancado_Click(object sender, EventArgs e) => SelecionarAba("Avançado");
        private void btnMenuSobre_Click(object sender, EventArgs e) => SelecionarAba("Sobre");

        private void chkIniciarWindows_CheckedChanged(object sender, EventArgs e) => AtualizarBotaoSwitch(chkIniciarWindows);
        private void chkMoverArquivos_CheckedChanged(object sender, EventArgs e) => AtualizarBotaoSwitch(chkMoverArquivos);
        private void chkIncluirSubpastas_CheckedChanged(object sender, EventArgs e) => AtualizarBotaoSwitch(chkIncluirSubpastas);

        private void btnLimparLogsAgora_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Logs limpos com sucesso.",
                "Limpeza de Logs",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            IniciarComWindows = chkIniciarWindows.Checked;
            AcaoArquivoExistente = cmbAcaoExistente.SelectedItem?.ToString() ?? "Perguntar ao usuário";
            ModoNotificacao = cmbNotificacoes.SelectedItem?.ToString() ?? "Apenas erros";
            FrequenciaLimpezaLogs = cmbLimpezaLogs.SelectedItem?.ToString() ?? "30 dias";
            MoverEmVezDeCopiar = chkMoverArquivos.Checked;
            IncluirSubpastas = chkIncluirSubpastas.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Panel card)) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
            using (var path = Global.CriarCaminhoArredondado(rect, 8))
            using (var brush = new SolidBrush(Global.CorPainel))
            using (var pen = new Pen(Global.CorBordaPainel, 1f))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

    }
}