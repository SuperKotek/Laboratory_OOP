using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using System.Windows;
using Laboratory1.Resources; // <-- Доступ к Strings.resx напрямую

namespace Laboratory1.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        [ObservableProperty] private string _timeValue = DateTime.Now.ToString("HH:mm:ss");

        public OneTimeBindingViewModel() => _ = UpdateAfterDelayAsync();

        private async Task UpdateAfterDelayAsync()
        {
            await Task.Delay(3000);
            var message = Strings.MsgUpdated;

            Application.Current.Dispatcher.Invoke(() => TimeValue = message);
        }
    }
}