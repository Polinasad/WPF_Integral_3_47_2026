using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPF_PLINQ.Classes;

namespace WPF_PLINQ
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //массив строк с числами
        private string[] strings = new string[0];

        public MainWindow()
        {
            InitializeComponent();
        }

        private void btFill_Click(object sender, RoutedEventArgs e)
        {
            if (!ReadInput(out int n, out int minValue, out int maxValue))
                return;

            strings = NumberGenerator.Generate(n, minValue, maxValue, new Random());
            tbStrings.Text = $"N = {strings.Length:N0}, первые строки {string.Join(", ", strings.Take(5))}";
        }

        //N не больше 5 000 000: строка весит намного больше числа int, больший массив занимает сотни мегабайт
        private bool ReadInput(out int n, out int minValue, out int maxValue)
        {
            n = 0;
            minValue = 0;
            maxValue = 0;
            if (!int.TryParse(tbCount.Text, out n) || !int.TryParse(tbMin.Text, out minValue) || !int.TryParse(tbMax.Text, out maxValue) ||
                n < 1 || n > 5000000 || minValue < 0 || maxValue > 999999999 || minValue > maxValue)
            {
                MessageBox.Show("Проверьте поля. N от 1 до 5 000 000, числа от 0 до 999 999 999, минимальное не больше максимального.", "Садыкова, ввод", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            return true;
        }
    }
}
