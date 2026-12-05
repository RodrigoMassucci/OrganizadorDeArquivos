using System;
using OrganizadorDeArquivos.View;

namespace OrganizadorDeArquivos
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new frmFileManager());
        }
    }
}