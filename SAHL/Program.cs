using SAHL.Startup;
using System;
using System.Windows.Forms;

namespace SAHL
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (!AppBootstrapper.Initialize())
                return;

            Application.Run(new frmLogin());
        }
    }
}
