using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Threading.Tasks;
using System.Windows;
using Laboratory1.Services;

namespace Laboratory1.ViewModels
{
    public partial class OneTimeBindingViewModel : ObservableObject
    {
        [ObservableProperty] private string _timeValue = DateTime.Now.ToString("HH:mm:ss");

        public OneTimeBindingViewModel() => _ = UpdateAfterDelayAsync();

        private async Task UpdateAfterDelayAsync()
        {
            await Task.Delay(3000);
            // В момент срабатывания таймера берем актуальную строку
            var message = LocalizationManager.Instance.MsgUpdated;
            Application.Current.Dispatcher.Invoke(() => TimeValue = message);
        }
    }
}