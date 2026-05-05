using System.Globalization;
using System.Windows;

namespace Laboratory1
{
    public partial class App : Application
    {
        public static CultureInfo CurrentCulture { get; private set; } =
            new CultureInfo("ru-RU");

        public static void SetCulture(string cultureCode)
        {
            CurrentCulture = new CultureInfo(cultureCode);
            Thread.CurrentThread.CurrentCulture = CurrentCulture;
            Thread.CurrentThread.CurrentUICulture = CurrentCulture;
        }
    }
}
