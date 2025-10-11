using System.Windows;
using System.Windows.Data;

namespace laba_5_041025
{
    public partial class Task2Window : Window
    {
        public Task2Window()
        {
            InitializeComponent();
        }

        private void Button_Click_back(object sender, RoutedEventArgs e)
        {
            MainWindow mmainWindow = new MainWindow();
            mmainWindow.Show();
            this.Close();
        }
    }
}