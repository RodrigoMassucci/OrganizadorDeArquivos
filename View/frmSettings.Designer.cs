using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrganizadorDeArquivos.View
{
    partial class frmSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblTitulo;
        private Panel pnlSidebar;
        private Button btnMenuGeral;
        private Button btnMenuAvancado;
        private Button btnMenuSobre;
        private Panel pnlConteudo;
        private Panel pnlRodape;
        private Button btnSalvar;
        private Button btnCancelar;

        // Aba Geral
        private Panel pnlGeral;
        private Label lblSecaoGeral;
        private Panel cardInit;
        private Label lblTituloInit;
        private Label lblSubInit;
        private Panel cardAcao;
        private Label lblTituloAcao;
        private Label lblSubAcao;
        private ComboBox cmbAcaoExistente;
        private Panel cardNotif;
        private Label lblTituloNotif;
        private Label lblSubNotif;
        private ComboBox cmbNotificacoes;
        private Panel cardLogs;
        private Label lblTituloLogs;
        private Label lblSubLogs;
        private ComboBox cmbLimpezaLogs;
        private Button btnLimparLogsAgora;

        // Aba Avançado
        private Panel pnlAvancado;
        private Label lblSecaoAvancado;
        private Panel cardMover;
        private Label lblTituloMover;
        private Label lblSubMover;
        private CheckBox chkMoverArquivos;
        private Panel cardSubpastas;
        private Label lblTituloSubpastas;
        private Label lblSubSubpastas;
        private CheckBox chkIncluirSubpastas;

        // Aba Sobre
        private Panel pnlSobre;
        private Label lblSecaoSobre;
        private Panel cardSobre;
        private Label lblTituloSobre;
        private Label lblSubSobre1;
        private Label lblSubSobre2;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlTopo = new Panel();
            lblTitulo = new Label();
            pnlSidebar = new Panel();
            btnMenuGeral = new Button();
            btnMenuAvancado = new Button();
            btnMenuSobre = new Button();
            pnlConteudo = new Panel();
            pnlGeral = new Panel();
            lblSecaoGeral = new Label();
            cardInit = new Panel();
            IniciarWindowsToggle = new OrganizadorDeArquivos.Model.ToggleSwitchControl();
            lblTituloInit = new Label();
            lblSubInit = new Label();
            cardAcao = new Panel();
            lblTituloAcao = new Label();
            lblSubAcao = new Label();
            cmbAcaoExistente = new ComboBox();
            cardNotif = new Panel();
            lblTituloNotif = new Label();
            lblSubNotif = new Label();
            cmbNotificacoes = new ComboBox();
            cardLogs = new Panel();
            lblTituloLogs = new Label();
            lblSubLogs = new Label();
            cmbLimpezaLogs = new ComboBox();
            btnLimparLogsAgora = new Button();
            pnlAvancado = new Panel();
            lblSecaoAvancado = new Label();
            cardMover = new Panel();
            lblTituloMover = new Label();
            lblSubMover = new Label();
            chkMoverArquivos = new CheckBox();
            cardSubpastas = new Panel();
            lblTituloSubpastas = new Label();
            lblSubSubpastas = new Label();
            chkIncluirSubpastas = new CheckBox();
            pnlSobre = new Panel();
            lblSecaoSobre = new Label();
            cardSobre = new Panel();
            lblTituloSobre = new Label();
            lblSubSobre1 = new Label();
            lblSubSobre2 = new Label();
            pnlRodape = new Panel();
            btnSalvar = new Button();
            btnCancelar = new Button();
            pnlTopo.SuspendLayout();
            pnlSidebar.SuspendLayout();
            pnlConteudo.SuspendLayout();
            pnlGeral.SuspendLayout();
            cardInit.SuspendLayout();
            cardAcao.SuspendLayout();
            cardNotif.SuspendLayout();
            cardLogs.SuspendLayout();
            pnlAvancado.SuspendLayout();
            cardMover.SuspendLayout();
            cardSubpastas.SuspendLayout();
            pnlSobre.SuspendLayout();
            cardSobre.SuspendLayout();
            pnlRodape.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTopo
            // 
            pnlTopo.BackColor = Color.FromArgb(20, 24, 35);
            pnlTopo.Controls.Add(lblTitulo);
            pnlTopo.Location = new Point(0, 0);
            pnlTopo.Name = "pnlTopo";
            pnlTopo.Size = new Size(820, 58);
            pnlTopo.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(241, 245, 249);
            lblTitulo.Location = new Point(20, 14);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(415, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "⚙  Configurações - Organizador de Arquivos";
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(20, 24, 35);
            pnlSidebar.Controls.Add(btnMenuGeral);
            pnlSidebar.Controls.Add(btnMenuAvancado);
            pnlSidebar.Controls.Add(btnMenuSobre);
            pnlSidebar.Location = new Point(0, 58);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(185, 392);
            pnlSidebar.TabIndex = 1;
            // 
            // btnMenuGeral
            // 
            btnMenuGeral.Cursor = Cursors.Hand;
            btnMenuGeral.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnMenuGeral.FlatStyle = FlatStyle.Flat;
            btnMenuGeral.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuGeral.ForeColor = SystemColors.ControlLightLight;
            btnMenuGeral.Location = new Point(10, 16);
            btnMenuGeral.Name = "btnMenuGeral";
            btnMenuGeral.Padding = new Padding(10, 0, 0, 0);
            btnMenuGeral.Size = new Size(165, 40);
            btnMenuGeral.TabIndex = 0;
            btnMenuGeral.Text = "⚙  Geral";
            btnMenuGeral.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuGeral.Click += btnMenuGeral_Click;
            // 
            // btnMenuAvancado
            // 
            btnMenuAvancado.Cursor = Cursors.Hand;
            btnMenuAvancado.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnMenuAvancado.FlatStyle = FlatStyle.Flat;
            btnMenuAvancado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuAvancado.ForeColor = SystemColors.ControlLightLight;
            btnMenuAvancado.Location = new Point(10, 64);
            btnMenuAvancado.Name = "btnMenuAvancado";
            btnMenuAvancado.Padding = new Padding(10, 0, 0, 0);
            btnMenuAvancado.Size = new Size(165, 40);
            btnMenuAvancado.TabIndex = 1;
            btnMenuAvancado.Text = "⚡  Avançado";
            btnMenuAvancado.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuAvancado.Click += btnMenuAvancado_Click;
            // 
            // btnMenuSobre
            // 
            btnMenuSobre.Cursor = Cursors.Hand;
            btnMenuSobre.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnMenuSobre.FlatStyle = FlatStyle.Flat;
            btnMenuSobre.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMenuSobre.ForeColor = SystemColors.ControlLightLight;
            btnMenuSobre.Location = new Point(10, 112);
            btnMenuSobre.Name = "btnMenuSobre";
            btnMenuSobre.Padding = new Padding(10, 0, 0, 0);
            btnMenuSobre.Size = new Size(165, 40);
            btnMenuSobre.TabIndex = 2;
            btnMenuSobre.Text = "ℹ  Sobre";
            btnMenuSobre.TextAlign = ContentAlignment.MiddleLeft;
            btnMenuSobre.Click += btnMenuSobre_Click;
            // 
            // pnlConteudo
            // 
            pnlConteudo.BackColor = Color.FromArgb(24, 29, 41);
            pnlConteudo.Controls.Add(pnlGeral);
            pnlConteudo.Controls.Add(pnlAvancado);
            pnlConteudo.Controls.Add(pnlSobre);
            pnlConteudo.Location = new Point(185, 58);
            pnlConteudo.Name = "pnlConteudo";
            pnlConteudo.Size = new Size(635, 392);
            pnlConteudo.TabIndex = 2;
            // 
            // pnlGeral
            // 
            pnlGeral.BackColor = Color.Transparent;
            pnlGeral.Controls.Add(lblSecaoGeral);
            pnlGeral.Controls.Add(cardInit);
            pnlGeral.Controls.Add(cardAcao);
            pnlGeral.Controls.Add(cardNotif);
            pnlGeral.Controls.Add(cardLogs);
            pnlGeral.Location = new Point(20, 14);
            pnlGeral.Name = "pnlGeral";
            pnlGeral.Size = new Size(595, 366);
            pnlGeral.TabIndex = 0;
            // 
            // lblSecaoGeral
            // 
            lblSecaoGeral.AutoSize = true;
            lblSecaoGeral.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSecaoGeral.ForeColor = Color.FromArgb(241, 245, 249);
            lblSecaoGeral.Location = new Point(0, 0);
            lblSecaoGeral.Name = "lblSecaoGeral";
            lblSecaoGeral.Size = new Size(201, 25);
            lblSecaoGeral.TabIndex = 0;
            lblSecaoGeral.Text = "Configurações Gerais";
            // 
            // cardInit
            // 
            cardInit.BackColor = Color.FromArgb(32, 38, 54);
            cardInit.Controls.Add(IniciarWindowsToggle);
            cardInit.Controls.Add(lblTituloInit);
            cardInit.Controls.Add(lblSubInit);
            cardInit.Location = new Point(0, 42);
            cardInit.Name = "cardInit";
            cardInit.Size = new Size(595, 68);
            cardInit.TabIndex = 1;
            // 
            // IniciarWindowsToggle
            // 
            IniciarWindowsToggle.Location = new Point(505, 20);
            IniciarWindowsToggle.Name = "IniciarWindowsToggle";
            IniciarWindowsToggle.Size = new Size(72, 30);
            IniciarWindowsToggle.TabIndex = 5;
            IniciarWindowsToggle.Text = "toggleSwitchControl1";
            // 
            // lblTituloInit
            // 
            lblTituloInit.AutoSize = true;
            lblTituloInit.BackColor = Color.Transparent;
            lblTituloInit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloInit.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloInit.Location = new Point(16, 10);
            lblTituloInit.Name = "lblTituloInit";
            lblTituloInit.Size = new Size(83, 17);
            lblTituloInit.TabIndex = 0;
            lblTituloInit.Text = "Inicialização";
            // 
            // lblSubInit
            // 
            lblSubInit.AutoSize = true;
            lblSubInit.BackColor = Color.Transparent;
            lblSubInit.Font = new Font("Segoe UI", 9F);
            lblSubInit.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubInit.Location = new Point(16, 34);
            lblSubInit.Name = "lblSubInit";
            lblSubInit.Size = new Size(128, 15);
            lblSubInit.TabIndex = 1;
            lblSubInit.Text = "Iniciar com o Windows";
            // 
            // cardAcao
            // 
            cardAcao.BackColor = Color.FromArgb(32, 38, 54);
            cardAcao.Controls.Add(lblTituloAcao);
            cardAcao.Controls.Add(lblSubAcao);
            cardAcao.Controls.Add(cmbAcaoExistente);
            cardAcao.Location = new Point(0, 120);
            cardAcao.Name = "cardAcao";
            cardAcao.Size = new Size(595, 68);
            cardAcao.TabIndex = 2;
            // 
            // lblTituloAcao
            // 
            lblTituloAcao.AutoSize = true;
            lblTituloAcao.BackColor = Color.Transparent;
            lblTituloAcao.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloAcao.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloAcao.Location = new Point(16, 10);
            lblTituloAcao.Name = "lblTituloAcao";
            lblTituloAcao.Size = new Size(85, 17);
            lblTituloAcao.TabIndex = 0;
            lblTituloAcao.Text = "Ação Padrão";
            // 
            // lblSubAcao
            // 
            lblSubAcao.AutoSize = true;
            lblSubAcao.BackColor = Color.Transparent;
            lblSubAcao.Font = new Font("Segoe UI", 9F);
            lblSubAcao.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubAcao.Location = new Point(16, 34);
            lblSubAcao.Name = "lblSubAcao";
            lblSubAcao.Size = new Size(200, 15);
            lblSubAcao.TabIndex = 1;
            lblSubAcao.Text = "Ao mover/copiar arquivos existentes";
            // 
            // cmbAcaoExistente
            // 
            cmbAcaoExistente.BackColor = Color.FromArgb(44, 52, 72);
            cmbAcaoExistente.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAcaoExistente.FlatStyle = FlatStyle.Flat;
            cmbAcaoExistente.ForeColor = Color.FromArgb(241, 245, 249);
            cmbAcaoExistente.FormattingEnabled = true;
            cmbAcaoExistente.Items.AddRange(new object[] { "Perguntar ao usuário", "Renomear automaticamente", "Substituir", "Ignorar" });
            cmbAcaoExistente.Location = new Point(355, 18);
            cmbAcaoExistente.Name = "cmbAcaoExistente";
            cmbAcaoExistente.Size = new Size(222, 25);
            cmbAcaoExistente.TabIndex = 2;
            // 
            // cardNotif
            // 
            cardNotif.BackColor = Color.FromArgb(32, 38, 54);
            cardNotif.Controls.Add(lblTituloNotif);
            cardNotif.Controls.Add(lblSubNotif);
            cardNotif.Controls.Add(cmbNotificacoes);
            cardNotif.Location = new Point(0, 198);
            cardNotif.Name = "cardNotif";
            cardNotif.Size = new Size(595, 68);
            cardNotif.TabIndex = 3;
            // 
            // lblTituloNotif
            // 
            lblTituloNotif.AutoSize = true;
            lblTituloNotif.BackColor = Color.Transparent;
            lblTituloNotif.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloNotif.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloNotif.Location = new Point(16, 10);
            lblTituloNotif.Name = "lblTituloNotif";
            lblTituloNotif.Size = new Size(84, 17);
            lblTituloNotif.TabIndex = 0;
            lblTituloNotif.Text = "Notificações";
            // 
            // lblSubNotif
            // 
            lblSubNotif.AutoSize = true;
            lblSubNotif.BackColor = Color.Transparent;
            lblSubNotif.Font = new Font("Segoe UI", 9F);
            lblSubNotif.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubNotif.Location = new Point(16, 34);
            lblSubNotif.Name = "lblSubNotif";
            lblSubNotif.Size = new Size(188, 15);
            lblSubNotif.TabIndex = 1;
            lblSubNotif.Text = "Mostrar notificações de conclusão";
            // 
            // cmbNotificacoes
            // 
            cmbNotificacoes.BackColor = Color.FromArgb(44, 52, 72);
            cmbNotificacoes.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNotificacoes.FlatStyle = FlatStyle.Flat;
            cmbNotificacoes.ForeColor = Color.FromArgb(241, 245, 249);
            cmbNotificacoes.FormattingEnabled = true;
            cmbNotificacoes.Items.AddRange(new object[] { "Apenas erros", "Sempre", "Nunca" });
            cmbNotificacoes.Location = new Point(355, 18);
            cmbNotificacoes.Name = "cmbNotificacoes";
            cmbNotificacoes.Size = new Size(222, 25);
            cmbNotificacoes.TabIndex = 2;
            // 
            // cardLogs
            // 
            cardLogs.BackColor = Color.FromArgb(32, 38, 54);
            cardLogs.Controls.Add(lblTituloLogs);
            cardLogs.Controls.Add(lblSubLogs);
            cardLogs.Controls.Add(cmbLimpezaLogs);
            cardLogs.Controls.Add(btnLimparLogsAgora);
            cardLogs.Location = new Point(0, 276);
            cardLogs.Name = "cardLogs";
            cardLogs.Size = new Size(595, 68);
            cardLogs.TabIndex = 4;
            // 
            // lblTituloLogs
            // 
            lblTituloLogs.AutoSize = true;
            lblTituloLogs.BackColor = Color.Transparent;
            lblTituloLogs.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloLogs.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloLogs.Location = new Point(16, 10);
            lblTituloLogs.Name = "lblTituloLogs";
            lblTituloLogs.Size = new Size(111, 17);
            lblTituloLogs.TabIndex = 0;
            lblTituloLogs.Text = "Limpeza de Logs";
            // 
            // lblSubLogs
            // 
            lblSubLogs.AutoSize = true;
            lblSubLogs.BackColor = Color.Transparent;
            lblSubLogs.Font = new Font("Segoe UI", 9F);
            lblSubLogs.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubLogs.Location = new Point(16, 34);
            lblSubLogs.Name = "lblSubLogs";
            lblSubLogs.Size = new Size(203, 15);
            lblSubLogs.TabIndex = 1;
            lblSubLogs.Text = "Limpar logs automaticamente a cada";
            // 
            // cmbLimpezaLogs
            // 
            cmbLimpezaLogs.BackColor = Color.FromArgb(44, 52, 72);
            cmbLimpezaLogs.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLimpezaLogs.FlatStyle = FlatStyle.Flat;
            cmbLimpezaLogs.ForeColor = Color.FromArgb(241, 245, 249);
            cmbLimpezaLogs.FormattingEnabled = true;
            cmbLimpezaLogs.Items.AddRange(new object[] { "7 dias", "15 dias", "30 dias", "Nunca" });
            cmbLimpezaLogs.Location = new Point(285, 18);
            cmbLimpezaLogs.Name = "cmbLimpezaLogs";
            cmbLimpezaLogs.Size = new Size(126, 25);
            cmbLimpezaLogs.TabIndex = 2;
            // 
            // btnLimparLogsAgora
            // 
            btnLimparLogsAgora.BackColor = Color.FromArgb(44, 52, 72);
            btnLimparLogsAgora.Cursor = Cursors.Hand;
            btnLimparLogsAgora.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnLimparLogsAgora.FlatStyle = FlatStyle.Flat;
            btnLimparLogsAgora.Font = new Font("Segoe UI", 9F);
            btnLimparLogsAgora.ForeColor = Color.FromArgb(241, 245, 249);
            btnLimparLogsAgora.Location = new Point(421, 18);
            btnLimparLogsAgora.Name = "btnLimparLogsAgora";
            btnLimparLogsAgora.Size = new Size(156, 32);
            btnLimparLogsAgora.TabIndex = 3;
            btnLimparLogsAgora.Text = "Limpar Logs Agora";
            btnLimparLogsAgora.UseVisualStyleBackColor = false;
            // 
            // pnlAvancado
            // 
            pnlAvancado.BackColor = Color.Transparent;
            pnlAvancado.Controls.Add(lblSecaoAvancado);
            pnlAvancado.Controls.Add(cardMover);
            pnlAvancado.Controls.Add(cardSubpastas);
            pnlAvancado.Location = new Point(20, 14);
            pnlAvancado.Name = "pnlAvancado";
            pnlAvancado.Size = new Size(595, 366);
            pnlAvancado.TabIndex = 1;
            pnlAvancado.Visible = false;
            // 
            // lblSecaoAvancado
            // 
            lblSecaoAvancado.AutoSize = true;
            lblSecaoAvancado.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSecaoAvancado.ForeColor = Color.FromArgb(241, 245, 249);
            lblSecaoAvancado.Location = new Point(0, 0);
            lblSecaoAvancado.Name = "lblSecaoAvancado";
            lblSecaoAvancado.Size = new Size(240, 25);
            lblSecaoAvancado.TabIndex = 0;
            lblSecaoAvancado.Text = "Configurações Avançadas";
            // 
            // cardMover
            // 
            cardMover.BackColor = Color.FromArgb(32, 38, 54);
            cardMover.Controls.Add(lblTituloMover);
            cardMover.Controls.Add(lblSubMover);
            cardMover.Controls.Add(chkMoverArquivos);
            cardMover.Location = new Point(0, 42);
            cardMover.Name = "cardMover";
            cardMover.Size = new Size(595, 68);
            cardMover.TabIndex = 1;
            // 
            // lblTituloMover
            // 
            lblTituloMover.AutoSize = true;
            lblTituloMover.BackColor = Color.Transparent;
            lblTituloMover.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloMover.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloMover.Location = new Point(16, 10);
            lblTituloMover.Name = "lblTituloMover";
            lblTituloMover.Size = new Size(144, 17);
            lblTituloMover.TabIndex = 0;
            lblTituloMover.Text = "Operação de Arquivos";
            // 
            // lblSubMover
            // 
            lblSubMover.AutoSize = true;
            lblSubMover.BackColor = Color.Transparent;
            lblSubMover.Font = new Font("Segoe UI", 9F);
            lblSubMover.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubMover.Location = new Point(16, 34);
            lblSubMover.Name = "lblSubMover";
            lblSubMover.Size = new Size(340, 15);
            lblSubMover.TabIndex = 1;
            lblSubMover.Text = "Mover arquivos da origem para o destino (desative para copiar)";
            // 
            // chkMoverArquivos
            // 
            chkMoverArquivos.Appearance = Appearance.Button;
            chkMoverArquivos.BackColor = Color.FromArgb(44, 52, 72);
            chkMoverArquivos.Checked = true;
            chkMoverArquivos.CheckState = CheckState.Checked;
            chkMoverArquivos.Cursor = Cursors.Hand;
            chkMoverArquivos.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            chkMoverArquivos.FlatAppearance.CheckedBackColor = Color.FromArgb(56, 189, 248);
            chkMoverArquivos.FlatStyle = FlatStyle.Flat;
            chkMoverArquivos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkMoverArquivos.ForeColor = Color.FromArgb(15, 23, 42);
            chkMoverArquivos.Location = new Point(505, 18);
            chkMoverArquivos.Name = "chkMoverArquivos";
            chkMoverArquivos.Size = new Size(72, 32);
            chkMoverArquivos.TabIndex = 2;
            chkMoverArquivos.Text = "ON";
            chkMoverArquivos.TextAlign = ContentAlignment.MiddleCenter;
            chkMoverArquivos.UseVisualStyleBackColor = false;
            // 
            // cardSubpastas
            // 
            cardSubpastas.BackColor = Color.FromArgb(32, 38, 54);
            cardSubpastas.Controls.Add(lblTituloSubpastas);
            cardSubpastas.Controls.Add(lblSubSubpastas);
            cardSubpastas.Controls.Add(chkIncluirSubpastas);
            cardSubpastas.Location = new Point(0, 120);
            cardSubpastas.Name = "cardSubpastas";
            cardSubpastas.Size = new Size(595, 68);
            cardSubpastas.TabIndex = 2;
            // 
            // lblTituloSubpastas
            // 
            lblTituloSubpastas.AutoSize = true;
            lblTituloSubpastas.BackColor = Color.Transparent;
            lblTituloSubpastas.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloSubpastas.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloSubpastas.Location = new Point(16, 10);
            lblTituloSubpastas.Name = "lblTituloSubpastas";
            lblTituloSubpastas.Size = new Size(153, 17);
            lblTituloSubpastas.TabIndex = 0;
            lblTituloSubpastas.Text = "Varredura de Diretórios";
            // 
            // lblSubSubpastas
            // 
            lblSubSubpastas.AutoSize = true;
            lblSubSubpastas.BackColor = Color.Transparent;
            lblSubSubpastas.Font = new Font("Segoe UI", 9F);
            lblSubSubpastas.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubSubpastas.Location = new Point(16, 34);
            lblSubSubpastas.Name = "lblSubSubpastas";
            lblSubSubpastas.Size = new Size(301, 15);
            lblSubSubpastas.TabIndex = 1;
            lblSubSubpastas.Text = "Incluir arquivos dentro de subpastas da pasta de origem";
            // 
            // chkIncluirSubpastas
            // 
            chkIncluirSubpastas.Appearance = Appearance.Button;
            chkIncluirSubpastas.BackColor = Color.FromArgb(44, 52, 72);
            chkIncluirSubpastas.Cursor = Cursors.Hand;
            chkIncluirSubpastas.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            chkIncluirSubpastas.FlatAppearance.CheckedBackColor = Color.FromArgb(56, 189, 248);
            chkIncluirSubpastas.FlatStyle = FlatStyle.Flat;
            chkIncluirSubpastas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            chkIncluirSubpastas.ForeColor = Color.FromArgb(241, 245, 249);
            chkIncluirSubpastas.Location = new Point(505, 18);
            chkIncluirSubpastas.Name = "chkIncluirSubpastas";
            chkIncluirSubpastas.Size = new Size(72, 32);
            chkIncluirSubpastas.TabIndex = 2;
            chkIncluirSubpastas.Text = "OFF";
            chkIncluirSubpastas.TextAlign = ContentAlignment.MiddleCenter;
            chkIncluirSubpastas.UseVisualStyleBackColor = false;
            // 
            // pnlSobre
            // 
            pnlSobre.BackColor = Color.Transparent;
            pnlSobre.Controls.Add(lblSecaoSobre);
            pnlSobre.Controls.Add(cardSobre);
            pnlSobre.Location = new Point(20, 14);
            pnlSobre.Name = "pnlSobre";
            pnlSobre.Size = new Size(595, 366);
            pnlSobre.TabIndex = 2;
            pnlSobre.Visible = false;
            // 
            // lblSecaoSobre
            // 
            lblSecaoSobre.AutoSize = true;
            lblSecaoSobre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSecaoSobre.ForeColor = Color.FromArgb(241, 245, 249);
            lblSecaoSobre.Location = new Point(0, 0);
            lblSecaoSobre.Name = "lblSecaoSobre";
            lblSecaoSobre.Size = new Size(176, 25);
            lblSecaoSobre.TabIndex = 0;
            lblSecaoSobre.Text = "Sobre o Programa";
            // 
            // cardSobre
            // 
            cardSobre.BackColor = Color.FromArgb(32, 38, 54);
            cardSobre.Controls.Add(lblTituloSobre);
            cardSobre.Controls.Add(lblSubSobre1);
            cardSobre.Controls.Add(lblSubSobre2);
            cardSobre.Location = new Point(0, 42);
            cardSobre.Name = "cardSobre";
            cardSobre.Size = new Size(595, 140);
            cardSobre.TabIndex = 1;
            // 
            // lblTituloSobre
            // 
            lblTituloSobre.AutoSize = true;
            lblTituloSobre.BackColor = Color.Transparent;
            lblTituloSobre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTituloSobre.ForeColor = Color.FromArgb(241, 245, 249);
            lblTituloSobre.Location = new Point(18, 16);
            lblTituloSobre.Name = "lblTituloSobre";
            lblTituloSobre.Size = new Size(275, 17);
            lblTituloSobre.TabIndex = 0;
            lblTituloSobre.Text = "Organizador de Arquivos (Windows Forms)";
            // 
            // lblSubSobre1
            // 
            lblSubSobre1.AutoSize = true;
            lblSubSobre1.BackColor = Color.Transparent;
            lblSubSobre1.Font = new Font("Segoe UI", 9F);
            lblSubSobre1.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubSobre1.Location = new Point(18, 46);
            lblSubSobre1.Name = "lblSubSobre1";
            lblSubSobre1.Size = new Size(528, 15);
            lblSubSobre1.TabIndex = 1;
            lblSubSobre1.Text = "Versão 1.0 • Ferramenta rápida para organização de arquivos por tipo, ano, extensão e renomeação.";
            // 
            // lblSubSobre2
            // 
            lblSubSobre2.AutoSize = true;
            lblSubSobre2.BackColor = Color.Transparent;
            lblSubSobre2.Font = new Font("Segoe UI", 9F);
            lblSubSobre2.ForeColor = Color.FromArgb(148, 163, 184);
            lblSubSobre2.Location = new Point(18, 76);
            lblSubSobre2.Name = "lblSubSobre2";
            lblSubSobre2.Size = new Size(242, 15);
            lblSubSobre2.TabIndex = 2;
            lblSubSobre2.Text = "Desenvolvido em C# (.NET Windows Forms).";
            // 
            // pnlRodape
            // 
            pnlRodape.BackColor = Color.FromArgb(20, 24, 35);
            pnlRodape.Controls.Add(btnSalvar);
            pnlRodape.Controls.Add(btnCancelar);
            pnlRodape.Location = new Point(0, 450);
            pnlRodape.Name = "pnlRodape";
            pnlRodape.Size = new Size(820, 70);
            pnlRodape.TabIndex = 3;
            // 
            // btnSalvar
            // 
            btnSalvar.BackColor = Color.FromArgb(56, 189, 248);
            btnSalvar.Cursor = Cursors.Hand;
            btnSalvar.FlatAppearance.BorderSize = 0;
            btnSalvar.FlatStyle = FlatStyle.Flat;
            btnSalvar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSalvar.ForeColor = Color.FromArgb(15, 23, 42);
            btnSalvar.Location = new Point(496, 15);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new Size(172, 40);
            btnSalvar.TabIndex = 0;
            btnSalvar.Text = "Salvar Alterações";
            btnSalvar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(44, 52, 72);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 10F);
            btnCancelar.ForeColor = Color.FromArgb(241, 245, 249);
            btnCancelar.Location = new Point(678, 15);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(118, 40);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // frmSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(24, 29, 41);
            ClientSize = new Size(820, 520);
            Controls.Add(pnlConteudo);
            Controls.Add(pnlSidebar);
            Controls.Add(pnlTopo);
            Controls.Add(pnlRodape);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmSettings";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Configurações - Organizador de Arquivos";
            pnlTopo.ResumeLayout(false);
            pnlTopo.PerformLayout();
            pnlSidebar.ResumeLayout(false);
            pnlConteudo.ResumeLayout(false);
            pnlGeral.ResumeLayout(false);
            pnlGeral.PerformLayout();
            cardInit.ResumeLayout(false);
            cardInit.PerformLayout();
            cardAcao.ResumeLayout(false);
            cardAcao.PerformLayout();
            cardNotif.ResumeLayout(false);
            cardNotif.PerformLayout();
            cardLogs.ResumeLayout(false);
            cardLogs.PerformLayout();
            pnlAvancado.ResumeLayout(false);
            pnlAvancado.PerformLayout();
            cardMover.ResumeLayout(false);
            cardMover.PerformLayout();
            cardSubpastas.ResumeLayout(false);
            cardSubpastas.PerformLayout();
            pnlSobre.ResumeLayout(false);
            pnlSobre.PerformLayout();
            cardSobre.ResumeLayout(false);
            cardSobre.PerformLayout();
            pnlRodape.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Model.ToggleSwitchControl IniciarWindowsToggle;
    }
}