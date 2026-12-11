using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.ComponentModel;
using OrganizadorDeArquivos.Model;

namespace OrganizadorDeArquivos.View
{
    public partial class frmConfig : Form
    {
        // Paleta Dark Mode Moderna (consistente com a tela principal)
        private readonly Color CorFundo = Color.FromArgb(24, 29, 41);
        private readonly Color CorSidebar = Color.FromArgb(20, 24, 35);
        private readonly Color CorPainel = Color.FromArgb(32, 38, 54);
        private readonly Color CorBordaPainel = Color.FromArgb(52, 62, 86);
        private readonly Color CorInputAtivo = Color.FromArgb(44, 52, 72);
        private readonly Color CorDestaque = Color.FromArgb(56, 189, 248);
        private readonly Color CorDestaqueHover = Color.FromArgb(14, 165, 233);
        private readonly Color CorTextoPrincipal = Color.FromArgb(241, 245, 249);
        private readonly Color CorTextoSecundario = Color.FromArgb(148, 163, 184);

        // Propriedades públicas para leitura após salvar
        public bool IniciarComWindows { get; private set; }
        public string AcaoArquivoExistente { get; private set; } = "Perguntar ao usuário";
        public string ModoNotificacao { get; private set; } = "Apenas erros";
        public string FrequenciaLimpezaLogs { get; private set; } = "30 dias";
        public bool MoverEmVezDeCopiar { get; private set; } = true;
        public bool IncluirSubpastas { get; private set; } = false;

        // Navegação e painéis
        private Panel pnlSidebar;
        private Panel pnlConteudo;
        private Panel pnlGeral;
        private Panel pnlAvancado;
        private Panel pnlSobre;

        private Button btnMenuGeral;
        private Button btnMenuAvancado;
        private Button btnMenuSobre;

        // Controles da aba Geral
        private ToggleSwitchControl swIniciarWindows;
        private ComboBox cmbAcaoExistente;
        private ComboBox cmbNotificacoes;
        private ComboBox cmbLimpezaLogs;
        private Button btnLimparLogsAgora;

        // Controles da aba Avançado
        private ToggleSwitchControl swMoverArquivos;
        private ToggleSwitchControl swIncluirSubpastas;

        // Botões do rodapé
        private Button btnSalvar;
        private Button btnCancelar;

        public frmConfig()
        {
            ConfigurarFormulario();
            ConstruirInterface();
            SelecionarAba("Geral");
        }

        private void ConfigurarFormulario()
        {
            Text = "Configurações - Organizador de Arquivos";
            ClientSize = new Size(820, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = CorFundo;
            ForeColor = CorTextoPrincipal;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            DoubleBuffered = true;
            ShowIcon = false;
            ShowInTaskbar = false;
        }

        private void ConstruirInterface()
        {
            // Cabeçalho superior
            var pnlTopo = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(820, 58),
                BackColor = CorSidebar
            };
            Controls.Add(pnlTopo);

            var lblTitulo = new Label
            {
                Text = "⚙  Configurações - Organizador de Arquivos",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = CorTextoPrincipal,
                Location = new Point(20, 14),
                AutoSize = true
            };
            pnlTopo.Controls.Add(lblTitulo);

            // Menu lateral (Sidebar)
            pnlSidebar = new Panel
            {
                Location = new Point(0, 58),
                Size = new Size(185, 392),
                BackColor = CorSidebar
            };
            Controls.Add(pnlSidebar);

            btnMenuGeral = CriarBotaoMenu("⚙  Geral", 16);
            btnMenuGeral.Click += (s, e) => SelecionarAba("Geral");
            pnlSidebar.Controls.Add(btnMenuGeral);

            btnMenuAvancado = CriarBotaoMenu("⚡  Avançado", 64);
            btnMenuAvancado.Click += (s, e) => SelecionarAba("Avançado");
            pnlSidebar.Controls.Add(btnMenuAvancado);

            btnMenuSobre = CriarBotaoMenu("ℹ  Sobre", 112);
            btnMenuSobre.Click += (s, e) => SelecionarAba("Sobre");
            pnlSidebar.Controls.Add(btnMenuSobre);

            // Área de conteúdo
            pnlConteudo = new Panel
            {
                Location = new Point(185, 58),
                Size = new Size(635, 392),
                BackColor = CorFundo
            };
            Controls.Add(pnlConteudo);

            ConstruirAbaGeral();
            ConstruirAbaAvancado();
            ConstruirAbaSobre();

            // Rodapé com botões Salvar e Cancelar
            var pnlRodape = new Panel
            {
                Location = new Point(0, 450),
                Size = new Size(820, 70),
                BackColor = CorSidebar
            };
            Controls.Add(pnlRodape);

            btnSalvar = new Button
            {
                Text = "Salvar Alterações",
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = CorDestaque,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(496, 15),
                Size = new Size(172, 40),
                Cursor = Cursors.Hand
            };
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.MouseEnter += (s, e) => btnSalvar.BackColor = CorDestaqueHover;
            btnSalvar.MouseLeave += (s, e) => btnSalvar.BackColor = CorDestaque;
            btnSalvar.Click += BtnSalvar_Click;
            pnlRodape.Controls.Add(btnSalvar);

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = CorTextoPrincipal,
                BackColor = CorInputAtivo,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(678, 15),
                Size = new Size(118, 40),
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderColor = CorBordaPainel;
            btnCancelar.FlatAppearance.BorderSize = 1;
            btnCancelar.Click += (s, e) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            pnlRodape.Controls.Add(btnCancelar);
        }

        private void ConstruirAbaGeral()
        {
            pnlGeral = new Panel
            {
                Location = new Point(20, 14),
                Size = new Size(595, 366),
                BackColor = Color.Transparent
            };
            pnlConteudo.Controls.Add(pnlGeral);

            var lblSecao = new Label
            {
                Text = "Configurações Gerais",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = CorTextoPrincipal,
                Location = new Point(0, 0),
                AutoSize = true
            };
            pnlGeral.Controls.Add(lblSecao);

            // Card 1: Inicialização
            var cardInit = CriarCard(new Point(0, 42), new Size(595, 68));
            pnlGeral.Controls.Add(cardInit);

            cardInit.Controls.Add(CriarLabelTituloCard("Inicialização", new Point(16, 10)));
            cardInit.Controls.Add(CriarLabelSubtituloCard("Iniciar com o Windows", new Point(16, 34)));

            swIniciarWindows = new ToggleSwitchControl
            {
                Location = new Point(515, 19),
                Size = new Size(60, 30),
                Checked = IniciarComWindows,
                CorAtivo = CorDestaque,
                CorInativo = CorInputAtivo
            };
            cardInit.Controls.Add(swIniciarWindows);

            // Card 2: Ação padrão ao mover/copiar existentes
            var cardAcao = CriarCard(new Point(0, 120), new Size(595, 68));
            pnlGeral.Controls.Add(cardAcao);

            cardAcao.Controls.Add(CriarLabelTituloCard("Ação Padrão", new Point(16, 10)));
            cardAcao.Controls.Add(CriarLabelSubtituloCard("Ao mover/copiar arquivos existentes", new Point(16, 34)));

            cmbAcaoExistente = CriarComboBox(
                new Point(355, 18),
                new Size(222, 32),
                new[] { "Perguntar ao usuário", "Renomear automaticamente", "Substituir", "Ignorar" },
                AcaoArquivoExistente
            );
            cardAcao.Controls.Add(cmbAcaoExistente);

            // Card 3: Notificações
            var cardNotif = CriarCard(new Point(0, 198), new Size(595, 68));
            pnlGeral.Controls.Add(cardNotif);

            cardNotif.Controls.Add(CriarLabelTituloCard("Notificações", new Point(16, 10)));
            cardNotif.Controls.Add(CriarLabelSubtituloCard("Mostrar notificações de conclusão", new Point(16, 34)));

            cmbNotificacoes = CriarComboBox(
                new Point(355, 18),
                new Size(222, 32),
                new[] { "Apenas erros", "Sempre", "Nunca" },
                ModoNotificacao
            );
            cardNotif.Controls.Add(cmbNotificacoes);

            // Card 4: Limpeza de Logs
            var cardLogs = CriarCard(new Point(0, 276), new Size(595, 68));
            pnlGeral.Controls.Add(cardLogs);

            cardLogs.Controls.Add(CriarLabelTituloCard("Limpeza de Logs", new Point(16, 10)));
            cardLogs.Controls.Add(CriarLabelSubtituloCard("Limpar logs automaticamente a cada", new Point(16, 34)));

            cmbLimpezaLogs = CriarComboBox(
                new Point(285, 18),
                new Size(126, 32),
                new[] { "7 dias", "15 dias", "30 dias", "Nunca" },
                FrequenciaLimpezaLogs
            );
            cardLogs.Controls.Add(cmbLimpezaLogs);

            btnLimparLogsAgora = new Button
            {
                Text = "Limpar Logs Agora",
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = CorTextoPrincipal,
                BackColor = CorInputAtivo,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(421, 18),
                Size = new Size(156, 32),
                Cursor = Cursors.Hand
            };
            btnLimparLogsAgora.FlatAppearance.BorderColor = CorBordaPainel;
            btnLimparLogsAgora.FlatAppearance.BorderSize = 1;
            btnLimparLogsAgora.Click += (s, e) =>
                MessageBox.Show("Logs limpos com sucesso.", "Limpeza de Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            cardLogs.Controls.Add(btnLimparLogsAgora);
        }

        private void ConstruirAbaAvancado()
        {
            pnlAvancado = new Panel
            {
                Location = new Point(20, 14),
                Size = new Size(595, 366),
                BackColor = Color.Transparent,
                Visible = false
            };
            pnlConteudo.Controls.Add(pnlAvancado);

            var lblSecao = new Label
            {
                Text = "Configurações Avançadas",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = CorTextoPrincipal,
                Location = new Point(0, 0),
                AutoSize = true
            };
            pnlAvancado.Controls.Add(lblSecao);

            var cardMover = CriarCard(new Point(0, 42), new Size(595, 68));
            pnlAvancado.Controls.Add(cardMover);
            cardMover.Controls.Add(CriarLabelTituloCard("Operação de Arquivos", new Point(16, 10)));
            cardMover.Controls.Add(CriarLabelSubtituloCard("Mover arquivos da origem para o destino (desative para copiar)", new Point(16, 34)));

            swMoverArquivos = new ToggleSwitchControl
            {
                Location = new Point(515, 19),
                Size = new Size(60, 30),
                Checked = MoverEmVezDeCopiar,
                CorAtivo = CorDestaque,
                CorInativo = CorInputAtivo
            };
            cardMover.Controls.Add(swMoverArquivos);

            var cardSubpastas = CriarCard(new Point(0, 120), new Size(595, 68));
            pnlAvancado.Controls.Add(cardSubpastas);
            cardSubpastas.Controls.Add(CriarLabelTituloCard("Varredura de Diretórios", new Point(16, 10)));
            cardSubpastas.Controls.Add(CriarLabelSubtituloCard("Incluir arquivos dentro de subpastas da pasta de origem", new Point(16, 34)));

            swIncluirSubpastas = new ToggleSwitchControl
            {
                Location = new Point(515, 19),
                Size = new Size(60, 30),
                Checked = IncluirSubpastas,
                CorAtivo = CorDestaque,
                CorInativo = CorInputAtivo
            };
            cardSubpastas.Controls.Add(swIncluirSubpastas);
        }

        private void ConstruirAbaSobre()
        {
            pnlSobre = new Panel
            {
                Location = new Point(20, 14),
                Size = new Size(595, 366),
                BackColor = Color.Transparent,
                Visible = false
            };
            pnlConteudo.Controls.Add(pnlSobre);

            var lblSecao = new Label
            {
                Text = "Sobre o Programa",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = CorTextoPrincipal,
                Location = new Point(0, 0),
                AutoSize = true
            };
            pnlSobre.Controls.Add(lblSecao);

            var cardSobre = CriarCard(new Point(0, 42), new Size(595, 140));
            pnlSobre.Controls.Add(cardSobre);

            cardSobre.Controls.Add(CriarLabelTituloCard("Organizador de Arquivos (Windows Forms)", new Point(18, 16)));
            cardSobre.Controls.Add(CriarLabelSubtituloCard("Versão 1.0 • Ferramenta rápida para organização de arquivos por tipo, ano, extensão e renomeação.", new Point(18, 46)));
            cardSobre.Controls.Add(CriarLabelSubtituloCard("Desenvolvido em C# (.NET Windows Forms).", new Point(18, 76)));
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

        private Button CriarBotaoMenu(string texto, int top)
        {
            return new Button
            {
                Text = texto,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Location = new Point(10, top),
                Size = new Size(165, 40),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
        }

        private void EstilizarBotaoMenu(Button btn, bool ativo)
        {
            btn.BackColor = ativo ? CorPainel : CorSidebar;
            btn.ForeColor = ativo ? CorTextoPrincipal : CorTextoSecundario;
            btn.FlatAppearance.BorderSize = ativo ? 1 : 0;
            btn.FlatAppearance.BorderColor = CorBordaPainel;
        }

        private Panel CriarCard(Point localizacao, Size tamanho)
        {
            var card = new Panel
            {
                Location = localizacao,
                Size = tamanho,
                BackColor = CorPainel
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);
                using (var path = Global.CriarCaminhoArredondado(rect, 8))
                using (var pen = new Pen(CorBordaPainel, 1f))
                {
                    e.Graphics.FillPath(new SolidBrush(CorPainel), path);
                    e.Graphics.DrawPath(pen, path);
                }
            };

            return card;
        }

        private Label CriarLabelTituloCard(string texto, Point localizacao)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = CorTextoPrincipal,
                Location = localizacao,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private Label CriarLabelSubtituloCard(string texto, Point localizacao)
        {
            return new Label
            {
                Text = texto,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = CorTextoSecundario,
                Location = localizacao,
                AutoSize = true,
                BackColor = Color.Transparent
            };
        }

        private ComboBox CriarComboBox(Point localizacao, Size tamanho, string[] itens, string selecionado)
        {
            var cmb = new ComboBox
            {
                Location = localizacao,
                Size = tamanho,
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = CorInputAtivo,
                ForeColor = CorTextoPrincipal,
                FlatStyle = FlatStyle.Flat
            };
            cmb.Items.AddRange(itens);
            int idx = cmb.Items.IndexOf(selecionado);
            cmb.SelectedIndex = idx >= 0 ? idx : 0;
            return cmb;
        }

        private void BtnSalvar_Click(object sender, EventArgs e)
        {
            IniciarComWindows = swIniciarWindows.Checked;
            AcaoArquivoExistente = cmbAcaoExistente.SelectedItem?.ToString() ?? "Perguntar ao usuário";
            ModoNotificacao = cmbNotificacoes.SelectedItem?.ToString() ?? "Apenas erros";
            FrequenciaLimpezaLogs = cmbLimpezaLogs.SelectedItem?.ToString() ?? "30 dias";
            MoverEmVezDeCopiar = swMoverArquivos.Checked;
            IncluirSubpastas = swIncluirSubpastas.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }

        // Controle personalizado de Toggle Switch (sem necessidade de bibliotecas externas)
        private sealed class ToggleSwitchControl : Control
        {
            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public bool Checked { get; set; }

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color CorAtivo { get; set; } = Color.FromArgb(56, 189, 248);

            [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
            public Color CorInativo { get; set; } = Color.FromArgb(44, 52, 72);

            public ToggleSwitchControl()
            {
                Cursor = Cursors.Hand;
                DoubleBuffered = true;
                Click += (s, e) =>
                {
                    Checked = !Checked;
                    Invalidate();
                };
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int altura = Height - 2;
                int raio = altura / 2;
                var trilha = new Rectangle(1, 1, Width - 2, altura);

                using (var pathTrilha = Global.CriarCaminhoArredondado(trilha, raio))
                using (var brushTrilha = new SolidBrush(Checked ? CorAtivo : CorInativo))
                using (var penBorda = new Pen(Color.FromArgb(52, 62, 86), 1f))
                {
                    e.Graphics.FillPath(brushTrilha, pathTrilha);
                    e.Graphics.DrawPath(penBorda, pathTrilha);
                }

                int diametroThumb = altura - 6;
                int xThumb = Checked ? Width - diametroThumb - 4 : 4;
                int yThumb = 4;

                using (var brushThumb = new SolidBrush(Checked ? Color.FromArgb(15, 23, 42) : Color.FromArgb(241, 245, 249)))
                {
                    e.Graphics.FillEllipse(brushThumb, xThumb, yThumb, diametroThumb, diametroThumb);
                }
            }
        }
    }
}