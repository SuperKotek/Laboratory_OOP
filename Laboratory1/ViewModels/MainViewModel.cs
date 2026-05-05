using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;

namespace Laboratory1.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<LanguageViewModel> _availableLanguages;

        [ObservableProperty]
        private LanguageViewModel? _selectedLanguage;

        public MainViewModel()
        {
            AvailableLanguages = new ObservableCollection<LanguageViewModel>
            {
                new LanguageViewModel("Русский", "ru-RU"),
                new LanguageViewModel("English", "en-US")
            };
            SelectedLanguage = AvailableLanguages.FirstOrDefault(l => l.CultureCode == "ru-RU");
        }

        [RelayCommand]
        private void ChangeLanguage()
        {
            if (SelectedLanguage == null) return;

            // Применяем культуру (детали зависят от ветки — см. ниже)
            App.SetCulture(SelectedLanguage.CultureCode);

            // Для обновления UI:
            // - В RESX: перегрузка ресурсов происходит автоматически
            // - В Dictionary: нужно перезагрузить Resources
            // - В External Lib: вызов метода обновления

            // Обновляем заголовок окна (пример динамического сообщения)
            if (Application.Current.MainWindow != null)
            {
                Application.Current.MainWindow.Title =
                    GetLocalizedString("AppTitle");
            }
        }

        // Абстрактный метод для получения строки (реализуется в каждой ветке)
        protected virtual string GetLocalizedString(string key) => key;
    }
}