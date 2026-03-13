using System;
using System.Windows.Forms;

namespace AnimacaoLunar
{
    internal static class Program
    {
        /// <summary>
        /// O ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Habilita estilos visuais modernos do Windows
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia o loop de mensagens do Windows com o nosso formulário
            Application.Run(new Form1());
        }
    }
}