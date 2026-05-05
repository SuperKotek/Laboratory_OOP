using Laboratory1.Core;
using System.Windows.Input;

namespace Laboratory1.ViewModels
{
    public class OneWayBindingViewModel : ViewModelBase
    {
        private int _counter;
        public int Counter
        {
            get => _counter;
            set { _counter = value; OnPropertyChanged(); }
        }
        public ICommand IncrementCommand { get; }

        public OneWayBindingViewModel() => IncrementCommand = new RelayCommand(() => Counter++);
    }
}