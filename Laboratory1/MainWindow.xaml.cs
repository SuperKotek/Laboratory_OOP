using System.Windows;
using System.Windows.Controls;
using Laboratory1.ViewModels;

namespace Laboratory1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LanguageComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DataContext is MainViewModel vm && vm.SelectedLanguage != null)
            {
                App.SetCulture(vm.SelectedLanguage.CultureCode);
            }
        }
    }
}