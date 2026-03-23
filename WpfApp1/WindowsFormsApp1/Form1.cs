using System.Windows;
using System.Windows.Input;

namespace WpfApp1
{
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        // ОБРАБОТЧИК ВВОДА ТОЛЬКО ЦИФР
        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Проверяем, является ли введенный символ цифрой
            foreach (char c in e.Text)
            {
                if (!char.IsDigit(c))
                {
                    e.Handled = true; // Блокируем ввод если не цифра
                    return;
                }
            }
        }

        // Обработчик кнопки (дополнительно)
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вы ввели: " + txtNumbersOnly.Text);
        }
    }
}