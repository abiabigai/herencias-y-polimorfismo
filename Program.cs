// ============================================================
// PUNTO DE ENTRADA - App1: Herencia
// ============================================================
using App1_Herencia.Forms;

namespace App1_Herencia
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmPrincipal());
        }
    }
}
