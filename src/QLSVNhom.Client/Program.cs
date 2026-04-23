using QLSVNhom.Core.Data;
using QLSVNhom.Core.Data.Academic;
using QLSVNhom.Core.Data.Auth;
using QLSVNhom.Core.Data.Staff;
using QLSVNhom.Core.Security;

namespace QLSVNhom.Client;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        var dbOptions = new DatabaseOptions
        {
            ConnectionString = AppSettings.ConnectionString
        };

        var connectionFactory = new SqlConnectionFactory(dbOptions);
        var runtime = new AppRuntime(
            new SqlAuthRepository(connectionFactory),
            new SqlAcademicRepository(connectionFactory),
            new SqlStaffRepository(connectionFactory),
            new RsaCryptoService());

        while (true)
        {
            using var bootstrapForm = new BootstrapForm(runtime);
            if (bootstrapForm.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (bootstrapForm.SelectedAction == BootstrapAction.Register)
            {
                using var registerForm = new DangKyNhanVienForm(runtime);
                registerForm.ShowDialog();
                continue;
            }

            using var loginForm = new LoginForm(runtime);
            if (loginForm.ShowDialog() != DialogResult.OK || loginForm.Session is null)
            {
                continue;
            }

            Application.Run(new MainForm(runtime, loginForm.Session));
            return;
        }
    }    
}