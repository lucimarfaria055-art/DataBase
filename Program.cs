using System;
using System.Windows.Forms;

namespace Parkour2D
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // Aqui dizemos para o sistema iniciar com a tela do Banco de Dados!
            Application.Run(new FormDb());
        }
    }
}