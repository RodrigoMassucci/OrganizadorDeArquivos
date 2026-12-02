//namespace OrganizadorDeArquivos
//{
//    internal static class Program
//    {
//        /// <summary>
//        ///  The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            ApplicationConfiguration.Initialize();
//            Application.Run(new Form1());
//        }
//    }
//}

using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace OrganizadorDeArquivos
{
    internal class Program
    {
        // Mapeamento de extensões para nomes de subpastas
        private static readonly Dictionary<string, string> Categorias = new(StringComparer.OrdinalIgnoreCase)
        {
            // Imagens
            { ".jpg", "Imagens" },
            { ".jpeg", "Imagens" },
            { ".png", "Imagens" },
            { ".gif", "Imagens" },
            { ".webp", "Imagens" },
            { ".bmp", "Imagens" },
            { ".svg", "Imagens" },

            // Documentos
            { ".pdf", "Documentos" },
            { ".doc", "Documentos" },
            { ".docx", "Documentos" },
            { ".txt", "Documentos" },
            { ".rtf", "Documentos" },
            { ".odt", "Documentos" },

            // Planilhas e Apresentações
            { ".xls", "Planilhas" },
            { ".xlsx", "Planilhas" },
            { ".csv", "Planilhas" },
            { ".ppt", "Apresentacoes" },
            { ".pptx", "Apresentacoes" },

            // Áudio e Vídeo
            { ".mp3", "Audio" },
            { ".wav", "Audio" },
            { ".mp4", "Videos" },
            { ".avi", "Videos" },
            { ".mkv", "Videos" },
            { ".mov", "Videos" },

            // Compactados e Executáveis
            { ".zip", "Compactados" },
            { ".rar", "Compactados" },
            { ".7z", "Compactados" },
            { ".exe", "Instaladores" },
            { ".msi", "Instaladores" }
        };

        // [STAThread] é obrigatório para diálogos do Windows Forms
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string? pastaSelecionada = SelecionarPasta();

            if (string.IsNullOrWhiteSpace(pastaSelecionada))
            {
                Console.WriteLine("Nenhuma pasta foi selecionada. Operação cancelada.");
                return;
            }

            Console.WriteLine($"Pasta selecionada: {pastaSelecionada}\n");
            OrganizarArquivos(pastaSelecionada);
            Console.WriteLine("\nOrganização concluída!");
        }

        private static string? SelecionarPasta()
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Selecione a pasta que deseja organizar",
                UseDescriptionForTitle = true,
                ShowNewFolderButton = true
            };

            return dialog.ShowDialog() == DialogResult.OK ? dialog.SelectedPath : null;
        }

        private static void OrganizarArquivos(string pastaBase)
        {
            // Pega apenas os arquivos no nível raiz da pasta escolhida
            string[] arquivos = Directory.GetFiles(pastaBase);

            foreach (string caminhoOrigem in arquivos)
            {
                try
                {
                    string nomeArquivo = Path.GetFileName(caminhoOrigem);
                    string extensao = Path.GetExtension(caminhoOrigem);

                    string nomeCategoria = ObterCategoria(extensao);
                    string pastaDestino = Path.Combine(pastaBase, nomeCategoria);

                    if (!Directory.Exists(pastaDestino))
                        Directory.CreateDirectory(pastaDestino);

                    string caminhoDestino = GaranteCaminhoUnico(Path.Combine(pastaDestino, nomeArquivo));

                    File.Move(caminhoOrigem, caminhoDestino);
                    Console.WriteLine($"[MOVIDO] {nomeArquivo} -> {nomeCategoria}/");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO] Falha ao mover '{Path.GetFileName(caminhoOrigem)}': {ex.Message}");
                }
            }
        }

        private static string ObterCategoria(string extensao)
        {
            if (!string.IsNullOrEmpty(extensao) && Categorias.TryGetValue(extensao, out string? categoria))
            {
                return categoria;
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