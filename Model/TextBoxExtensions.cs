using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrganizadorDeArquivos.Model
{
    public static class TextBoxExtensions
    {
        public static Panel ArredondarTextBox(
            this TextBox txt,
            int raio,
            Color corBordaNormal,
            Color corBordaFoco,
            int paddingHorizontal = 10)
        {
            // 1. Guarda a posição e o tamanho originais do TextBox
            var parentOriginal = txt.Parent;
            var localizacaoOriginal = txt.Location;
            var larguraOriginal = txt.Width;
            int indexOriginal = parentOriginal.Controls.GetChildIndex(txt);

            // 2. Remove a borda nativa do TextBox e ajusta a cor de fundo
            txt.BorderStyle = BorderStyle.None;
            if (txt.BackColor == SystemColors.Window)
                txt.BackColor = Color.White;

            // 3. Cria o painel que servirá de moldura arredondada
            var container = new Panel
            {
                Location = localizacaoOriginal,
                Size = new Size(larguraOriginal, txt.Height + 12), // Altura confortável
                BackColor = txt.BackColor,
                Cursor = Cursors.IBeam
            };

            // Variável para controlar a cor atual da borda
            Color corBordaAtual = corBordaNormal;

            // 4. Posiciona o TextBox centralizado verticalmente dentro do painel
            txt.Location = new Point(paddingHorizontal, (container.Height - txt.Height) / 2);
            txt.Width = container.Width - (paddingHorizontal * 2);
            txt.Anchor = AnchorStyles.Left | AnchorStyles.Right;

            // 5. Troca o TextBox pelo Painel na tela
            parentOriginal.Controls.Remove(txt);
            container.Controls.Add(txt);
            parentOriginal.Controls.Add(container);
            parentOriginal.Controls.SetChildIndex(container, indexOriginal);

            // 6. Aplica o arredondamento e o desenho da borda dinâmica
            container.Arredondar(raio); // Usa o método de extensão anterior (sem borda fixa)

            container.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, container.Width - 1, container.Height - 1);

                using (var path = Global.CriarCaminhoArredondado(rect, raio))
                using (var pen = new Pen(corBordaAtual, 1.5f))
                {
                    e.Graphics.DrawPath(pen, path);
                }
            };

            // 7. Eventos de interação (Foco e Clique)
            txt.Enter += (s, e) => { corBordaAtual = corBordaFoco; container.Invalidate(); };
            txt.Leave += (s, e) => { corBordaAtual = corBordaNormal; container.Invalidate(); };
            container.Click += (s, e) => txt.Focus(); // Foca no texto mesmo clicando na margem

            return container;
        }

    }
}
