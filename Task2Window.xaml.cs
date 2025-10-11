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

        private void Button_Click_clear(object sender, RoutedEventArgs e)
        {
            LeftTextBox.Text = "";
            RightTextBox.Text = "";
        }

        private void Button_Click_close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}