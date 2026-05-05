using System.Globalization;
using System.Threading;
using System.Windows;
using Laboratory1.Services;

namespace Laboratory1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            LocalizationService.SetCulture("ru-RU");
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ru-RU");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ru-RU");
        }
    }
}
