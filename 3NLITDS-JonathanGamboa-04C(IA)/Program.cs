using System;
using System.Windows.Forms;

namespace _3NLITDS_JonathanGamboa_04C
{
    internal static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia el formulario principal
            Application.Run(new Form1());
        }
    }
}
