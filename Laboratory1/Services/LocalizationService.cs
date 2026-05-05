using System.Windows;

namespace Laboratory1.Services
{
    public static class LocalizationService
    {
        public static void SetCulture(string cultureCode)
        {
            var uri = new Uri($"Resources/Localization/Strings.{cultureCode}.xaml", UriKind.Relative);
            var newDict = new ResourceDictionary { Source = uri };

            var merged = Application.Current.Resources.MergedDictionaries;
            // Ищем существующий словарь локализации по ключу или пути
            var existing = merged.FirstOrDefault(d => d.Source?.OriginalString.Contains("Strings.") == true);

            if (existing != null) merged.Remove(existing);
            merged.Insert(0, newDict); // Вставляем в начало для приоритета переопределения
        }

        public static string GetString(string key) =>
            Application.Current.TryFindResource(key) as string ?? key;
    }
}