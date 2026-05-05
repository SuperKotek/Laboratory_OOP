using CommunityToolkit.Mvvm.ComponentModel;
using Laboratory1.Services;

namespace Laboratory1.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _inputText = LocalizationManager.Instance.TwoWayBinding_Placeholder;
    }
}