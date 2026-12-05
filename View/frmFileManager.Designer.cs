namespace OrganizadorDeArquivos.View
{
    partial class frmFileManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFileManager));
            lblTitulo = new Label();
            lblSecaoPastas = new Label();
            pnlPastas = new Panel();
            btnBuscaDestino = new Button();
            txtPastaDestino = new TextBox();
            btnBuscarOrigem = new Button();
            txtPastaOrigem = new TextBox();
            lblOrigem = new Label();
            lblDestino = new Label();
            lblSecaoRegras = new Label();
            pnlRegras = new Panel();
            txtNomePadrao = new TextBox();
            txtExtensao = new TextBox();
            chkRenomear = new CheckBox();
            chkPorExtensao = new CheckBox();
            chkPorAno = new CheckBox();
            chkPorTipo = new CheckBox();
            btnIniciar = new Button();
            btnConfiguracoes = new Button();
            pnlPastas.SuspendLayout();
            pnlRegras.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 17.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = Color.FromArgb(241, 245, 249);
            lblTitulo.Location = new Point(28, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(326, 31);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "⚙  Organizador de Arquivos";
            // 
            // lblSecaoPastas
            // 
            lblSecaoPastas.AutoSize = true;
            lblSecaoPastas.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSecaoPastas.ForeColor = Color.FromArgb(148, 163, 184);
            lblSecaoPastas.Location = new Point(28, 66);
            lblSecaoPastas.Name = "lblSecaoPastas";
            lblSecaoPastas.Size = new Size(51, 19);
            lblSecaoPastas.TabIndex = 1;
            lblSecaoPastas.Text = "Pastas";
            // 
            // pnlPastas
            // 
            pnlPastas.BackColor = Color.FromArgb(32, 38, 54);
            pnlPastas.Controls.Add(btnBuscaDestino);
            pnlPastas.Controls.Add(txtPastaDestino);
            pnlPastas.Controls.Add(btnBuscarOrigem);
            pnlPastas.Controls.Add(txtPastaOrigem);
            pnlPastas.Controls.Add(lblOrigem);
            pnlPastas.Controls.Add(lblDestino);
            pnlPastas.Location = new Point(28, 90);
            pnlPastas.Name = "pnlPastas";
            pnlPastas.Size = new Size(704, 112);
            pnlPastas.TabIndex = 2;
            // 
            // btnBuscaDestino
            // 
            btnBuscaDestino.BackColor = Color.FromArgb(44, 52, 72);
            btnBuscaDestino.Cursor = Cursors.Hand;
            btnBuscaDestino.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnBuscaDestino.FlatStyle = FlatStyle.Flat;
            btnBuscaDestino.ForeColor = Color.White;
            btnBuscaDestino.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscaDestino.Location = new Point(582, 58);
            btnBuscaDestino.Name = "btnBuscaDestino";
            btnBuscaDestino.Size = new Size(104, 32);
            btnBuscaDestino.TabIndex = 7;
            btnBuscaDestino.Text = "📁  Buscar...";
            btnBuscaDestino.TextAlign = ContentAlignment.MiddleRight;
            btnBuscaDestino.UseVisualStyleBackColor = false;
            btnBuscaDestino.Click += BtnBuscarDestino_Click;
            // 
            // txtPastaDestino
            // 
            txtPastaDestino.BackColor = Color.FromArgb(44, 52, 72);
            txtPastaDestino.BorderStyle = BorderStyle.FixedSingle;
            txtPastaDestino.Enabled = false;
            txtPastaDestino.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPastaDestino.ForeColor = Color.FromArgb(241, 245, 249);
            txtPastaDestino.Location = new Point(138, 58);
            txtPastaDestino.Name = "txtPastaDestino";
            txtPastaDestino.PlaceholderText = " Selecione a pasta de destino... (Opcional)";
            txtPastaDestino.ReadOnly = true;
            txtPastaDestino.Size = new Size(432, 23);
            txtPastaDestino.TabIndex = 6;
            // 
            // btnBuscarOrigem
            // 
            btnBuscarOrigem.BackColor = Color.FromArgb(44, 52, 72);
            btnBuscarOrigem.Cursor = Cursors.Hand;
            btnBuscarOrigem.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnBuscarOrigem.FlatStyle = FlatStyle.Flat;
            btnBuscarOrigem.ForeColor = Color.White;
            btnBuscarOrigem.ImageAlign = ContentAlignment.MiddleLeft;
            btnBuscarOrigem.Location = new Point(585, 14);
            btnBuscarOrigem.Name = "btnBuscarOrigem";
            btnBuscarOrigem.Size = new Size(104, 32);
            btnBuscarOrigem.TabIndex = 5;
            btnBuscarOrigem.Text = "📁  Buscar...";
            btnBuscarOrigem.TextAlign = ContentAlignment.MiddleRight;
            btnBuscarOrigem.UseVisualStyleBackColor = false;
            btnBuscarOrigem.Click += BtnBuscarOrigem_Click;
            // 
            // txtPastaOrigem
            // 
            txtPastaOrigem.BackColor = Color.FromArgb(44, 52, 72);
            txtPastaOrigem.BorderStyle = BorderStyle.FixedSingle;
            txtPastaOrigem.Enabled = false;
            txtPastaOrigem.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPastaOrigem.ForeColor = Color.FromArgb(241, 245, 249);
            txtPastaOrigem.Location = new Point(138, 14);
            txtPastaOrigem.Name = "txtPastaOrigem";
            txtPastaOrigem.PlaceholderText = " Selecione a pasta de origem... (Obrigatório)";
            txtPastaOrigem.ReadOnly = true;
            txtPastaOrigem.Size = new Size(432, 23);
            txtPastaOrigem.TabIndex = 4;
            // 
            // lblOrigem
            // 
            lblOrigem.AutoSize = true;
            lblOrigem.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOrigem.Location = new Point(18, 20);
            lblOrigem.Name = "lblOrigem";
            lblOrigem.Size = new Size(91, 17);
            lblOrigem.TabIndex = 3;
            lblOrigem.Text = "Pasta Origem";
            lblOrigem.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDestino
            // 
            lblDestino.AutoSize = true;
            lblDestino.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDestino.Location = new Point(18, 65);
            lblDestino.Name = "lblDestino";
            lblDestino.Size = new Size(99, 19);
            lblDestino.TabIndex = 2;
            lblDestino.Text = "Pasta Destino";
            // 
            // lblSecaoRegras
            // 
            lblSecaoRegras.AutoSize = true;
            lblSecaoRegras.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblSecaoRegras.ForeColor = Color.FromArgb(148, 163, 184);
            lblSecaoRegras.Location = new Point(28, 218);
            lblSecaoRegras.Name = "lblSecaoRegras";
            lblSecaoRegras.Size = new Size(165, 19);
            lblSecaoRegras.TabIndex = 3;
            lblSecaoRegras.Text = "Regras de Organização";
            // 
            // pnlRegras
            // 
            pnlRegras.Controls.Add(txtNomePadrao);
            pnlRegras.Controls.Add(txtExtensao);
            pnlRegras.Controls.Add(chkRenomear);
            pnlRegras.Controls.Add(chkPorExtensao);
            pnlRegras.Controls.Add(chkPorAno);
            pnlRegras.Controls.Add(chkPorTipo);
            pnlRegras.Location = new Point(28, 244);
            pnlRegras.Name = "pnlRegras";
            pnlRegras.Size = new Size(704, 134);
            pnlRegras.TabIndex = 4;
            // 
            // txtNomePadrao
            // 
            txtNomePadrao.BackColor = Color.FromArgb(44, 52, 72);
            txtNomePadrao.BorderStyle = BorderStyle.FixedSingle;
            txtNomePadrao.Font = new Font("Verdana", 9.75F);
            txtNomePadrao.ForeColor = Color.FromArgb(241, 245, 249);
            txtNomePadrao.Location = new Point(522, 74);
            txtNomePadrao.Name = "txtNomePadrao";
            txtNomePadrao.PlaceholderText = "Novo nome padrão...";
            txtNomePadrao.Size = new Size(164, 23);
            txtNomePadrao.TabIndex = 10;
            // 
            // txtExtensao
            // 
            txtExtensao.BackColor = Color.FromArgb(44, 52, 72);
            txtExtensao.BorderStyle = BorderStyle.FixedSingle;
            txtExtensao.Font = new Font("Verdana", 9.75F);
            txtExtensao.ForeColor = Color.FromArgb(241, 245, 249);
            txtExtensao.Location = new Point(161, 74);
            txtExtensao.Name = "txtExtensao";
            txtExtensao.PlaceholderText = " ex: .pdf, .docx";
            txtExtensao.Size = new Size(165, 23);
            txtExtensao.TabIndex = 9;
            // 
            // chkRenomear
            // 
            chkRenomear.AutoSize = true;
            chkRenomear.Location = new Point(344, 83);
            chkRenomear.Name = "chkRenomear";
            chkRenomear.Size = new Size(175, 23);
            chkRenomear.TabIndex = 8;
            chkRenomear.Text = "📝  Renomear Arquivos";
            chkRenomear.UseVisualStyleBackColor = true;
            chkRenomear.CheckedChanged += checkBox_CheckedChanged;
            // 
            // chkPorExtensao
            // 
            chkPorExtensao.AutoSize = true;
            chkPorExtensao.Location = new Point(18, 83);
            chkPorExtensao.Name = "chkPorExtensao";
            chkPorExtensao.Size = new Size(133, 23);
            chkPorExtensao.TabIndex = 7;
            chkPorExtensao.Text = "📰  Por Extensão";
            chkPorExtensao.UseVisualStyleBackColor = true;
            chkPorExtensao.CheckedChanged += checkBox_CheckedChanged;
            // 
            // chkPorAno
            // 
            chkPorAno.AutoSize = true;
            chkPorAno.Location = new Point(344, 22);
            chkPorAno.Name = "chkPorAno";
            chkPorAno.Size = new Size(236, 23);
            chkPorAno.TabIndex = 6;
            chkPorAno.Text = "📅  Organizar por Ano de Criação";
            chkPorAno.UseVisualStyleBackColor = true;
            chkPorAno.CheckedChanged += checkBox_CheckedChanged;
            // 
            // chkPorTipo
            // 
            chkPorTipo.AutoSize = true;
            chkPorTipo.Location = new Point(20, 22);
            chkPorTipo.Name = "chkPorTipo";
            chkPorTipo.Size = new Size(238, 23);
            chkPorTipo.TabIndex = 5;
            chkPorTipo.Text = "📄  Organizar por Tipo de Arquivo";
            chkPorTipo.UseVisualStyleBackColor = true;
            chkPorTipo.CheckedChanged += checkBox_CheckedChanged;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.FromArgb(56, 189, 248);
            btnIniciar.Cursor = Cursors.Hand;
            btnIniciar.FlatAppearance.BorderSize = 0;
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnIniciar.ForeColor = Color.FromArgb(15, 23, 42);
            btnIniciar.Location = new Point(28, 396);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(540, 48);
            btnIniciar.TabIndex = 5;
            btnIniciar.Text = "▶  Iniciar Organização";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += BtnIniciar_Click;
            btnIniciar.MouseEnter += btnIniciar_MouseEnter;
            btnIniciar.MouseLeave += btnIniciar_MouseLeave;
            // 
            // btnConfiguracoes
            // 
            btnConfiguracoes.BackColor = Color.FromArgb(44, 52, 72);
            btnConfiguracoes.Cursor = Cursors.Hand;
            btnConfiguracoes.FlatAppearance.BorderColor = Color.FromArgb(52, 62, 86);
            btnConfiguracoes.FlatStyle = FlatStyle.Flat;
            btnConfiguracoes.Location = new Point(580, 396);
            btnConfiguracoes.Name = "btnConfiguracoes";
            btnConfiguracoes.Size = new Size(152, 48);
            btnConfiguracoes.TabIndex = 6;
            btnConfiguracoes.Text = "⚙  Configurações";
            btnConfiguracoes.UseVisualStyleBackColor = false;
            btnConfiguracoes.Click += BtnConfiguracoes_Click;
            // 
            // frmFileManager
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(24, 29, 41);
            ClientSize = new Size(759, 473);
            Controls.Add(btnConfiguracoes);
            Controls.Add(btnIniciar);
            Controls.Add(pnlRegras);
            Controls.Add(lblSecaoRegras);
            Controls.Add(pnlPastas);
            Controls.Add(lblTitulo);
            Controls.Add(lblSecaoPastas);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(241, 245, 249);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(775, 512);
            MinimizeBox = false;
            MinimumSize = new Size(775, 512);
            Name = "frmFileManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Organizaor de Arquivos";
            pnlPastas.ResumeLayout(false);
            pnlPastas.PerformLayout();
            pnlRegras.ResumeLayout(false);
            pnlRegras.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblSecaoPastas;
        private Panel pnlPastas;
        private Label lblDestino;
        private Label lblOrigem;
        private TextBox txtPastaOrigem;
        private Button btnBuscarOrigem;
        private TextBox txtPastaDestino;
        private Button btnBuscaDestino;
        private Label lblSecaoRegras;
        private Panel pnlRegras;
        private CheckBox chkPorTipo;
        private CheckBox chkPorExtensao;
        private CheckBox chkPorAno;
        private CheckBox chkRenomear;
        private TextBox txtNomePadrao;
        private TextBox txtExtensao;
        private Button btnIniciar;
        private Button btnConfiguracoes;
    }
}