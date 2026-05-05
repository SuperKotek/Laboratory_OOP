using CommunityToolkit.Mvvm.ComponentModel;
using Laboratory1.Services;

namespace Laboratory1.ViewModels
{
    public partial class DefaultBindingViewModel : ObservableObject
    {
        // Берем текст из менеджера. Если язык сменится, мы обновим это свойство вручную (см. ниже)
        [ObservableProperty]
        private string _defaultText = LocalizationManager.Instance.DefaultBinding_Placeholder;
    }
}