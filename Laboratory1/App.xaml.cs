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
            SetCulture("ru-RU");
        }

        public static void SetCulture(string cultureCode)
        {
            Thread.CurrentThread.CurrentCulture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(cultureCode);

            // Вызываем метод сервиса, который обновит JSON и отправит сигнал в UI
            LocalizationService.Instance.LoadCulture(cultureCode);
        }
    }
}