using Laboratory1.Core;
using System;
using System.Windows.Threading;

namespace Laboratory1.ViewModels
{
    public class OneTimeBindingViewModel : ViewModelBase
    {
        private string _timeValue = DateTime.Now.ToString("HH:mm:ss");
        public string TimeValue
        {
            get => _timeValue;
            set { _timeValue = value; OnPropertyChanged(); }
        }

        public OneTimeBindingViewModel()
        {
            // Через 3 секунды значение изменится, но UI НЕ обновится из-за Mode=OneTime в XAML
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(3) };
            timer.Tick += (s, e) => { TimeValue = "Обновлено в VM!"; timer.Stop(); };
            timer.Start();
        }
    }
}