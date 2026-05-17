using System.Configuration;
using System.Data;
using System.Net.Security;
using System.Windows;
using DemoAppElectro.Windows;

namespace DemoAppElectro
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs e)
        {
           var AuthWindow = new AuthWindow();
            AuthWindow.Show();
        }
        

    }

}
