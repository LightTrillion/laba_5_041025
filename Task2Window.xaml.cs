using System.Windows;
using System.Windows.Controls;

namespace laba_5_041025
{
    public partial class Task2Window : Window
    {
        public Task2Window()
        {
            InitializeComponent();
            cmbTextAppearance.SelectedIndex = 0;
            UpdateCloseButtonState();
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateCloseButtonState();
        }

        private void UpdateCloseButtonState()
        {
            bool bothEmpty = string.IsNullOrEmpty(txtBox1.Text) && string.IsNullOrEmpty(txtBox2.Text);
            btnClose.IsEnabled = bothEmpty;

        }

        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            txtBox1.Clear();
            txtBox2.Clear();
            UpdateCloseButtonState();
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void CmbTextAppearance_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbTextAppearance.SelectedItem is ComboBoxItem selectedItem)
            {
                string styleType = selectedItem.Tag as string;

                switch (styleType)
                {
                    case "Normal":
                        ApplyTextStyle(txtBox1, "Normal", 12, "Black");
                        ApplyTextStyle(txtBox2, "Normal", 12, "Black");
                        break;
                    case "Header":
                        ApplyTextStyle(txtBox1, "Arial", 16, "DarkBlue");
                        ApplyTextStyle(txtBox2, "Arial", 16, "DarkBlue");
                        break;
                    case "Code":
                        ApplyTextStyle(txtBox1, "Consolas", 14, "DarkGreen");
                        ApplyTextStyle(txtBox2, "Consolas", 14, "DarkGreen");
                        break;
                    case "Highlighted":
                        ApplyTextStyle(txtBox1, "Verdana", 14, "Purple");
                        ApplyTextStyle(txtBox2, "Verdana", 14, "Purple");
                        break;
                }
            }
        }

        private void ApplyTextStyle(TextBox textBox, string fontFamily, double fontSize, string foregroundColor)
        {
            textBox.FontFamily = new System.Windows.Media.FontFamily(fontFamily);
            textBox.FontSize = fontSize;
            textBox.Foreground = new System.Windows.Media.SolidColorBrush(
                (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(foregroundColor));
        }

        private void ReturnButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainopen = new MainWindow();
            mainopen.Show();
            this.Close();
        }
    }
}
