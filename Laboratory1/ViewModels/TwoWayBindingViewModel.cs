using CommunityToolkit.Mvvm.ComponentModel;

namespace Laboratory1.ViewModels
{
    public partial class TwoWayBindingViewModel : ObservableObject
    {
        [ObservableProperty] private string _inputText = "Ввод текста здесь - ";
    }
}