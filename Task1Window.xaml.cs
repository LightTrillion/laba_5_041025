using System.Windows;
using System.Windows.Controls;

namespace laba_5_041025
{
    public partial class Task1Window : Window
    {
        public Task1Window()
        {
            InitializeComponent();
        }

        private void ChkDisableButtons_Changed(object sender, RoutedEventArgs e)
        {
            CheckBox checkBox = sender as CheckBox;
            var buttons = FindVisualChildren<Button>(this);

            foreach (Button button in buttons)
            {
                if (button.Content?.ToString()?.Contains("Тестовая кнопка") == true)
                {
                    button.IsEnabled = !(checkBox?.IsChecked ?? false);
                }
            }
        }

        private static System.Collections.Generic.IEnumerable<T> FindVisualChildren<T>(DependencyObject depObj) where T : DependencyObject
        {
            if (depObj != null)
            {
                for (int i = 0; i < System.Windows.Media.VisualTreeHelper.GetChildrenCount(depObj); i++)
                {
                    DependencyObject child = System.Windows.Media.VisualTreeHelper.GetChild(depObj, i);
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    foreach (T childOfChild in FindVisualChildren<T>(child))
                    {
                        yield return childOfChild;
                    }
                }
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainopen = new MainWindow();
            mainopen.Show();
            this.Close();
        }
    }
}