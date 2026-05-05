using Laboratory1.Core;

namespace Laboratory1.ViewModels
{
    public class TriggersViewModel : ViewModelBase
    {
        private bool _isEnabled;
        public bool IsEnabled { get => _isEnabled; set { _isEnabled = value; OnPropertyChanged(); } }

        private bool _conditionA;
        public bool ConditionA { get => _conditionA; set { _conditionA = value; OnPropertyChanged(); } }

        private bool _conditionB;
        public bool ConditionB { get => _conditionB; set { _conditionB = value; OnPropertyChanged(); } }
    }
}