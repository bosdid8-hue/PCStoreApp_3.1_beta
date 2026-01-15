using System.Configuration;
using System.Data;
using System.Windows;

namespace WpfApp4
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            Services.DatabaseService.InitializeDatabase();
            base.OnStartup(e);
        }

    }
}
