using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using static System.Net.Mime.MediaTypeNames;

namespace OrganizadorDeArquivos.Model
{
    internal class Gerenciar
    {
        private string PastaOrigem { get; set; }
        private string PastaDestino { get; set; }
        private bool TipoArquivo { get; set; }
        private bool SubPastaPorAno { get; set; }
        private string? Extensao { get; set; }
        private string? NomePadrao { get; set; }

        public Gerenciar(string pstOrigem, string pstDestino, bool chkPorTipo, bool chkPorAno, string? txtExtensao, string? txtNomePadrao)
        {
            PastaOrigem = pstOrigem;
            PastaDestino = pstDestino;
            TipoArquivo = chkPorTipo;
            SubPastaPorAno = chkPorAno;
            Extensao = txtExtensao;
            NomePadrao = txtNomePadrao;

            OrganizarArquivos();
        }

        private void OrganizarArquivos()
        {
            // Pega apenas os arquivos no nível raiz da pasta escolhida
            DirectoryInfo directoryInfo = new DirectoryInfo(PastaOrigem);
            FileInfo[] files = directoryInfo.GetFiles();

            foreach (FileInfo file in files)
            {
                try
                {
                    DateTime dtCriacao = file.CreationTime;

                    string nomeArquivo = file.Name;
                    string extensao = file.Extension;

                    string nomeCategoria = ObterCategoria(extensao);
                    string pastaDestino = Path.Combine(PastaDestino, nomeCategoria);

                    if (!Directory.Exists(pastaDestino))
                        Directory.CreateDirectory(pastaDestino);

                    string caminhoDestino = GaranteCaminhoUnico(Path.Combine(pastaDestino, nomeArquivo));

                    File.Move(PastaOrigem, caminhoDestino);

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO] Falha ao mover '{Path.GetFileName("")}': {ex.Message}");
                }
            }
        }

        private string ObterCategoria(string extensao)
        {
            string? nomesubPasta = null;

            if (!string.IsNullOrEmpty(nomesubPasta))
            {
                return nomesubPasta;
            }

            // Se não tiver extensão ou não estiver mapeada, usa a extensão sem ponto ou "Outros"
            return string.IsNullOrEmpty(extensao)
                ? "Outros"
                : extensao.TrimStart('.').ToUpperInvariant();
        }

        // Evita exceção caso já exista um arquivo com o mesmo nome na pasta de destino
        private static string GaranteCaminhoUnico(string caminhoCompleto)
        {
            if (!File.Exists(caminhoCompleto))
                return caminhoCompleto;

            string diretorio = Path.GetDirectoryName(caminhoCompleto)!;
            string nomeSemExtensao = Path.GetFileNameWithoutExtension(caminhoCompleto);
            string extensao = Path.GetExtension(caminhoCompleto);

            int contador = 1;
            string novoCaminho;

            do
            {
                novoCaminho = Path.Combine(diretorio, $"{nomeSemExtensao} ({contador}){extensao}");
                contador++;
            } while (File.Exists(novoCaminho));

            return novoCaminho;
        }
    }
}
