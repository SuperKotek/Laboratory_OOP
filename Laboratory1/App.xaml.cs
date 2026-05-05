using System.Globalization;
using System.Threading;
using System.Windows;
using WPFLocalizeExtension.Engine;

namespace Laboratory1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Устанавливаем язык по умолчанию
            SetCulture("ru-RU");
        }

        public static void SetCulture(string cultureCode)
        {
            var culture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            // Библиотека автоматически обновит весь UI при смене этого свойства
            LocalizeDictionary.Instance.Culture = culture;
        }
    }
}