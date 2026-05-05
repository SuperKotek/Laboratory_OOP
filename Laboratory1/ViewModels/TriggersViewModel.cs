using CommunityToolkit.Mvvm.ComponentModel;

namespace Laboratory1.ViewModels
{
    public partial class TriggersViewModel : ObservableObject
    {
        [ObservableProperty]
        private bool _isEnabled;

        [ObservableProperty]
        private bool _conditionA;

        [ObservableProperty]
        private bool _conditionB;
    }
}