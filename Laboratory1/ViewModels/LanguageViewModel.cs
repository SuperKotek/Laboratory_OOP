using CommunityToolkit.Mvvm.ComponentModel;

namespace Laboratory1.ViewModels
{
    public partial class LanguageViewModel : ObservableObject
    {
        [ObservableProperty] private string _displayName;
        [ObservableProperty] private string _cultureCode;

        public LanguageViewModel(string displayName, string cultureCode)
        {
            DisplayName = displayName;
            CultureCode = cultureCode;
        }
    }
}