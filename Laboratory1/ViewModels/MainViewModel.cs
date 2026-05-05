using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Laboratory1;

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
            // По умолчанию выбираем русский
            SelectedLanguage = AvailableLanguages[0];
        }

        [RelayCommand]
        private void ChangeLanguage()
        {
            if (SelectedLanguage != null)
            {
                App.SetCulture(SelectedLanguage.CultureCode);
            }
        }
    }
}