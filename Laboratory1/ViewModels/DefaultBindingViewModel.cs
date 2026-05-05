using Laboratory1.Core;

namespace Laboratory1.ViewModels
{
    public class DefaultBindingViewModel : ViewModelBase
    {
        private string _defaultText = "Текст по умолчанию (TwoWay у TextBox)";
        public string DefaultText
        {
            get => _defaultText;
            set { _defaultText = value; OnPropertyChanged(); }
        }
    }
}