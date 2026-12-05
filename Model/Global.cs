using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorDeArquivos.Model
{
    static class Global
    {
        // Paleta Dark Mode Moderna
        public static readonly Color CorFundo = Color.FromArgb(24, 29, 41);
        public static readonly Color CorPainel = Color.FromArgb(32, 38, 54);
        public static readonly Color CorBordaPainel = Color.FromArgb(52, 62, 86);
        public static readonly Color CorInputAtivo = Color.FromArgb(44, 52, 72);
        public static readonly Color CorInputInativo = Color.FromArgb(28, 33, 46);
        public static readonly Color CorDestaque = Color.FromArgb(56, 189, 248);
        public static readonly Color CorDestaqueHover = Color.FromArgb(14, 165, 233);
        public static readonly Color CorTextoPrincipal = Color.FromArgb(241, 245, 249);
        public static readonly Color CorTextoSecundario = Color.FromArgb(148, 163, 184);
        public const int RaioPadrao = 10;

        public static void SelecionarPasta(TextBox campoAlvo)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Selecione uma pasta";
                dialog.UseDescriptionForTitle = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    campoAlvo.Text = dialog.SelectedPath;
                }
            }
        }

        public static Panel CriarPainelArredondado(Point localizacao, Size tamanho, int raio)
        {
            var painel = new Panel
            {
                Location = localizacao,
                Size = tamanho,
                BackColor = Global.CorPainel
            };

            painel.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, painel.Width - 1, painel.Height - 1);
                using (var path = CriarCaminhoArredondado(rect, raio))
                using (var pen = new Pen(Global.CorBordaPainel, 1f))
                {
                    e.Graphics.FillPath(new SolidBrush(Global.CorPainel), path);
                    e.Graphics.DrawPath(pen, path);
                }
            };

            return painel;
        }

        public static TextBox CriarTextBox(Point localizacao, Size tamanho, string placeholder, bool somenteLeitura)
        {
            var txt = new TextBox
            {
                Location = localizacao,
                Size = tamanho,
                BackColor = Global.CorInputAtivo,
                ForeColor = Global.CorTextoPrincipal,
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = somenteLeitura,
                PlaceholderText = placeholder
            };
            return txt;
        }

        public static CheckBox CriarCheckBox(string texto, Point localizacao, Size tamanho)
        {
            return new CheckBox
            {
                Text = texto,
                Location = localizacao,
                Size = tamanho,
                ForeColor = Global.CorTextoPrincipal,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand
            };
        }

        public static Button CriarBotaoSecundario(string texto, Point localizacao, Size tamanho)
        {
            var btn = new Button
            {
                Text = texto,
                Location = localizacao,
                Size = tamanho,
                BackColor = Global.CorInputAtivo,
                ForeColor = Global.CorTextoPrincipal,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Global.CorBordaPainel;
            btn.FlatAppearance.BorderSize = 1;
            return btn;
        }

        // Funciona para Panel, Button, PictureBox, Label, Form, etc.
        public static void Arredondar(this Control controle, int raio, Color? corBorda = null, float espessuraBorda = 1f)
        {
            // Se for botão, remove a borda padrão quadrada do Windows
            if (controle is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }

            // Função que atualiza o recorte (Region) sempre que o tamanho mudar
            void AtualizarRegiao()
            {
                if (controle.Width <= 0 || controle.Height <= 0) return;

                var rect = new Rectangle(0, 0, controle.Width, controle.Height);
                using (var path = CriarCaminhoArredondado(rect, raio))
                {
                    controle.Region?.Dispose();
                    controle.Region = new Region(path);
                }
            }

            // Aplica imediatamente e reage caso o controle mude de tamanho
            AtualizarRegiao();
            controle.Resize += (s, e) => AtualizarRegiao();

            // Desenha a borda suavizada (AntiAlias) se uma cor for informada
            if (corBorda.HasValue)
            {
                controle.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    var rectBorda = new Rectangle(0, 0, controle.Width - 1, controle.Height - 1);

                    using (var path = CriarCaminhoArredondado(rectBorda, raio))
                    using (var pen = new Pen(corBorda.Value, espessuraBorda))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                };
            }
        }

        public static GraphicsPath CriarCaminhoArredondado(Rectangle rect, int raio)
        {
            int diametro = raio * 2;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, diametro, diametro, 180, 90);
            path.AddArc(rect.Right - diametro, rect.Y, diametro, diametro, 270, 90);
            path.AddArc(rect.Right - diametro, rect.Bottom - diametro, diametro, diametro, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diametro, diametro, diametro, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
