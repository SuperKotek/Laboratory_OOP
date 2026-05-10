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

        [RelayCommand]
        private void ChangeLanguage()
        {
            if (SelectedLanguage == null) return;
            // Вызываем метод смены языка из App
            Laboratory1.App.SetCulture(SelectedLanguage.CultureCode);
        }
    }
}