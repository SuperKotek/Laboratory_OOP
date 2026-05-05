using Laboratory1.Core;

namespace Laboratory1.ViewModels
{
    public class TwoWayBindingViewModel : ViewModelBase
    {
        private string _inputText = "Введи текст...";
        public string InputText
        {
            get => _inputText;
            set { _inputText = value; OnPropertyChanged(); }
        }
    }
}