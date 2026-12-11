using OrganizadorDeArquivos.Model;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OrganizadorDeArquivos.View
{
    public partial class frmFileManager : Form
    {
        // Controles de pastas
        private TextBox txtPastaOrigem1;
        private TextBox txtPastaDestino1;
        private Button btnBuscarOrigem1;
        private Button btnBuscarDestino1;

        // Regras de organização
        private CheckBox chkPorTipo1;
        private CheckBox chkPorAno1;
        private CheckBox chkPorExtensao1;
        private TextBox txtExtensao1;
        private CheckBox chkRenomear1;
        private TextBox txtNomePadrao1;

        // Botões inferiores
        private Button btnIniciar1;
        private Button btnConfiguracoes1;



        public frmFileManager()
        {
            InitializeComponent();
            //ConfigurarFormulario();
            //ConstruirInterface();
            //AtualizarEstadoControles();
            EditarComponentes();
            TooltipConfig();
        }

        public void TooltipConfig()
        {
            var tooltip = new ToolTip
            {
                AutoPopDelay = 5000,
                InitialDelay = 500,
                ReshowDelay = 200,
                ShowAlways = true
            };
            tooltip.SetToolTip(btnBuscarOrigem, "Clique para selecionar a pasta de origem dos arquivos.");
            tooltip.SetToolTip(btnBuscaDestino, "Clique para selecionar a pasta de destino dos arquivos organizados.");
            tooltip.SetToolTip(chkPorTipo, "Organiza os arquivos em subpastas com base no tipo de arquivo (ex: Imagens, Documentos).");
            tooltip.SetToolTip(chkPorAno, "Organiza os arquivos em subpastas com base no ano de criação do arquivo.");
            tooltip.SetToolTip(chkPorExtensao, "Organiza os arquivos em subpastas com base na extensão do arquivo (ex: .pdf, .docx).");
            tooltip.SetToolTip(txtExtensao, "Digite as extensões desejadas separadas por vírgula (ex: .pdf, .docx).");
            tooltip.SetToolTip(chkRenomear, "Renomeia os arquivos durante a organização com um nome padrão seguido de um número sequencial.");
            tooltip.SetToolTip(txtNomePadrao, "Digite o novo nome padrão para os arquivos renomeados (ex: Documento_).");
        }

        private void ConfigurarFormulario()
        {
            Text = "Organizador de Arquivos";
            ClientSize = new Size(760, 470);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Global.CorFundo;
            ForeColor = Global.CorTextoPrincipal;
            Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            DoubleBuffered = true;
            ShowIcon = false;
        }

        private void ConstruirInterface()
        {
            // Cabeçalho
            var lblTitulo = new Label
            {
                //Text = "⚙  Organizador de Arquivos",
                Text = "  Organizador de Arquivos",
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Global.CorTextoPrincipal,
                Location = new Point(28, 20),
                AutoSize = true
            };
            Controls.Add(lblTitulo);

            // Seção 1: Pastas
            var lblSecaoPastas = new Label
            {
                Text = "Pastas",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Global.CorTextoSecundario,
                Location = new Point(28, 66),
                AutoSize = true
            };
            Controls.Add(lblSecaoPastas);

            var pnlPastas = Global.CriarPainelArredondado(new Point(28, 92), new Size(704, 112), Global.RaioPadrao);
            Controls.Add(pnlPastas);

            var lblOrigem = new Label
            {
                Text = "Pasta Origem",
                ForeColor = Global.CorTextoPrincipal,
                Location = new Point(18, 22),
                Size = new Size(115, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlPastas.Controls.Add(lblOrigem);

            txtPastaOrigem = Global.CriarTextBox(new Point(138, 19), new Size(432, 30), "Selecione a pasta de origem...", true);
            pnlPastas.Controls.Add(txtPastaOrigem);

            btnBuscarOrigem = Global.CriarBotaoSecundario("📁  Buscar...", new Point(582, 18), new Size(104, 32));
            btnBuscarOrigem.Click += (s, e) => Global.SelecionarPasta(txtPastaOrigem);
            pnlPastas.Controls.Add(btnBuscarOrigem);

            var lblDestino = new Label
            {
                Text = "Pasta Destino",
                ForeColor = Global.CorTextoPrincipal,
                Location = new Point(18, 62),
                Size = new Size(115, 24),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnlPastas.Controls.Add(lblDestino);

            txtPastaDestino1 = Global.CriarTextBox(new Point(138, 59), new Size(432, 30), "Selecione a pasta de destino...", true);
            pnlPastas.Controls.Add(txtPastaDestino1);

            //btnBuscarDestino = Global.CriarBotaoSecundario("📁  Buscar...", new Point(582, 58), new Size(104, 32));
            btnBuscarDestino1 = Global.CriarBotaoSecundario("  Buscar...", new Point(582, 58), new Size(104, 32));
            btnBuscarDestino1.Click += (s, e) => Global.SelecionarPasta(txtPastaDestino1);
            pnlPastas.Controls.Add(btnBuscarDestino1);

            // Seção 2: Regras de Organização
            var lblSecaoRegras = new Label
            {
                Text = "Regras de Organização",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Global.CorTextoSecundario,
                Location = new Point(28, 218),
                AutoSize = true
            };
            Controls.Add(lblSecaoRegras);

            var pnlRegras = Global.CriarPainelArredondado(new Point(28, 244), new Size(704, 134), 10);
            Controls.Add(pnlRegras);

            chkPorTipo1 = Global.CriarCheckBox("📄  Organizar por Tipo de Arquivo", new Point(20, 22), new Size(310, 28));
            pnlRegras.Controls.Add(chkPorTipo1);

            chkPorAno1 = Global.CriarCheckBox("📅  Organizar por Ano de Criação", new Point(356, 22), new Size(320, 28));
            pnlRegras.Controls.Add(chkPorAno1);

            chkPorExtensao1 = Global.CriarCheckBox("📰  Por Extensão", new Point(20, 74), new Size(132, 28));
            chkPorExtensao1.CheckedChanged += (s, e) => AtualizarEstadoControles();
            pnlRegras.Controls.Add(chkPorExtensao1);

            txtExtensao1 = Global.CriarTextBox(new Point(156, 73), new Size(165, 30), "ex: .pdf, .docx", false);
            pnlRegras.Controls.Add(txtExtensao1);

            chkRenomear1 = Global.CriarCheckBox("📝  Renomear Arquivos", new Point(356, 74), new Size(162, 28));
            chkRenomear1.CheckedChanged += (s, e) => AtualizarEstadoControles();
            pnlRegras.Controls.Add(chkRenomear1);

            txtNomePadrao1 = Global.CriarTextBox(new Point(522, 73), new Size(164, 30), "Novo nome padrão...", false);
            pnlRegras.Controls.Add(txtNomePadrao1);

            // Seção 3: Botões principais
            btnIniciar1 = new Button
            {
                Text = "▶  Iniciar Organização",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                BackColor = Global.CorDestaque,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(28, 396),
                Size = new Size(540, 48),
                Cursor = Cursors.Hand
            };
            btnIniciar1.FlatAppearance.BorderSize = 0;
            btnIniciar1.MouseEnter += (s, e) => btnIniciar1.BackColor = Global.CorDestaqueHover;
            btnIniciar1.MouseLeave += (s, e) => btnIniciar1.BackColor = Global.CorDestaque;
            //btnIniciar1.Click += BtnIniciar_Click;
            Controls.Add(btnIniciar1);

            btnConfiguracoes1 = Global.CriarBotaoSecundario("⚙  Configurações", new Point(580, 396), new Size(152, 48));
            //btnConfiguracoes1.Click += BtnConfiguracoes_Click;
            Controls.Add(btnConfiguracoes1);
        }

        private void AtualizarEstadoControles()
        {
            bool extensaoAtiva = chkPorExtensao.Checked;
            txtExtensao.Enabled = extensaoAtiva;
            txtExtensao.BackColor = extensaoAtiva ? Global.CorInputAtivo : Global.CorInputInativo;
            if (!extensaoAtiva)
            {
                txtExtensao.Clear();
            }

            bool renomearAtivo = chkRenomear.Checked;
            txtNomePadrao.Enabled = renomearAtivo;
            txtNomePadrao.BackColor = renomearAtivo ? Global.CorInputAtivo : Global.CorInputInativo;
            if (!renomearAtivo)
            {
                txtNomePadrao.Clear();
            }
        }

        private void BtnBuscarOrigem_Click(object sender, EventArgs e)
        {
            Global.SelecionarPasta(txtPastaOrigem);
            txtPastaOrigem.Enabled = true;
        }

        private void BtnBuscarDestino_Click(object sender, EventArgs e)
        {
            Global.SelecionarPasta(txtPastaDestino);
        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPastaOrigem.Text))
            {
                MessageBox.Show(
                    "Selecione a pasta de origem antes de continuar.",
                    "Diretório Obrigatório",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            Gerenciar gerenciar = new Gerenciar(
                txtPastaOrigem.Text,
                txtPastaDestino.Text is not null ? txtPastaDestino.Text : txtPastaOrigem.Text,
                chkPorTipo.Checked,
                chkPorAno.Checked,
                chkPorExtensao.Checked ? txtExtensao.Text : null,
                chkRenomear.Checked ? txtNomePadrao.Text : null
            );
        }

        private void BtnConfiguracoes_Click(object sender, EventArgs e)
        {
            //using (var telaConfig = new frmConfig())
            //{
            //    if (telaConfig.ShowDialog(this) == DialogResult.OK)
            //    {
            //        // Aqui você pode ler as propriedades salvas, ex.:
            //        // var acao = telaConfig.AcaoArquivoExistente;
            //    }
            //}

            using (var telaConfig = new frmSettings())
            {
                if (telaConfig.ShowDialog(this) == DialogResult.OK)
                {
                    // Aqui você pode ler as propriedades salvas, ex.:
                    // var acao = telaConfig.AcaoArquivoExistente;
                }
            }
        }

        private void EditarComponentes()
        {
            // Arredonda um botão sem borda
            btnBuscarOrigem.Arredondar(10);
            btnBuscaDestino.Arredondar(10);
            btnIniciar.Arredondar(10);
            btnConfiguracoes.Arredondar(10);

            // Arredonda um painel com borda personalizada
            pnlPastas.Arredondar(15, Global.CorBordaPainel, 1.5f);
            pnlRegras.Arredondar(15, Global.CorBordaPainel, 1.5f);

            // Arredonda um txt com borda
            txtPastaOrigem.ArredondarTextBox(raio: 8, corBordaNormal: Global.CorBordaPainel, corBordaFoco: Global.CorDestaque);
            txtPastaDestino.ArredondarTextBox(raio: 8, corBordaNormal: Global.CorBordaPainel, corBordaFoco: Global.CorDestaque);
            txtExtensao.ArredondarTextBox(raio: 8, corBordaNormal: Global.CorBordaPainel, corBordaFoco: Global.CorDestaque);
            txtNomePadrao.ArredondarTextBox(raio: 8, corBordaNormal: Global.CorBordaPainel, corBordaFoco: Global.CorDestaque);

            btnBuscarOrigem.Focus();
        }

        private void btnIniciar_MouseEnter(object sender, EventArgs e)
        {
            btnIniciar.BackColor = Global.CorDestaqueHover;
        }

        private void btnIniciar_MouseLeave(object sender, EventArgs e)
        {
            btnIniciar.BackColor = Global.CorDestaque;
        }

        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarEstadoControles();
        }
    }
}
