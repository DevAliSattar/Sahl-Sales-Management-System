using SAHL.Activation;
using SAHL.Security;
using System.Windows.Forms;

namespace SAHL.Startup
{
    public static class AppBootstrapper
    {
        public static bool Initialize()
        {
            if (!LicenseManager.IsActivated())
            {
                using (frmActivation activationForm = new frmActivation())
                {
                    if (activationForm.ShowDialog() != DialogResult.OK || !LicenseManager.IsActivated())
                        return false;
                }
            }

            return DatabaseBootstrapper.EnsureDatabaseReady();
        }
    }
}
