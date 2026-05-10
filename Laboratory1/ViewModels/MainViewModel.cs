using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Laboratory1.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<LanguageViewModel> _availableLanguages = [];

        [ObservableProperty]
        private LanguageViewModel? _selectedLanguage;

        public MainViewModel()
        {
            AvailableLanguages =
            [
                new LanguageViewModel("Русский", "ru-RU"),
                new LanguageViewModel("English", "en-US")
            ];
            SelectedLanguage = AvailableLanguages[0];
        }

        // Этот метод вызывается автоматически при изменении SelectedLanguage
        // CommunityToolkit.Mvvm генерирует его вызов сам
        partial void OnSelectedLanguageChanged(LanguageViewModel? value)
        {
            if (value != null)
            {
                Laboratory1.App.SetCulture(value.CultureCode);
            }
        }
    }
}