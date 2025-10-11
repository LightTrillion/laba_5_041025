using System.Windows;

namespace laba_5_041025
{
    public partial class Task1Window : Window
    {
        public Task1Window()
        {
            InitializeComponent();
        }

        private void Button_Click_close(object sender, RoutedEventArgs e)
        {
            MainWindow mmainwindow = new MainWindow();
            mmainwindow.Show();
            this.Close();
        }
    }
}