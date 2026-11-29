using System.Windows.Forms;
using SistemaExpedientes.Forms;

namespace SistemaExpedientes
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}
