using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics.Metrics;

namespace Laboratory1.ViewModels
{
    public partial class OneWayBindingViewModel : ObservableObject
    {
        [ObservableProperty] private int _counter;

        // Генерирует свойство IncrementCommand типа IRelayCommand
        [RelayCommand]
        private void Increment() => Counter++;
    }
}