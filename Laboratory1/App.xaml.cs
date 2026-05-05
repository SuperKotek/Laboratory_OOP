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
            var culture = new CultureInfo(cultureCode);

            // Меняем культуру текущего потока
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // Уведомляем интерфейс, что ресурсы обновились
            LocalizationManager.Instance.Refresh();
        }
    }
}