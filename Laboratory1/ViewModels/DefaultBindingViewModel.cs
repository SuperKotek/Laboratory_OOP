using CommunityToolkit.Mvvm.ComponentModel;

namespace Laboratory1.ViewModels
{
    public partial class DefaultBindingViewModel : ObservableObject
    {
        [ObservableProperty] private string _defaultText = "Ввод текста здесь - ";
    }
}