using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OrganizadorDeArquivos.Model
{
    // Controle personalizado de Toggle Switch (sem necessidade de bibliotecas externas)
    public class ToggleSwitchControl : Control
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
