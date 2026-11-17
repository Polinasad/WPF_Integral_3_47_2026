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
        //массив строк с числами, пока он пустой, кнопки запросов выключены
        private string[] strings = new string[0];

        //условия запросов, порядок как в cbCondition
        private readonly Func<string, bool>[] conditions =
        {
            StringQueries.IsEven,
            StringQueries.IsOdd,
            StringQueries.IsSecondAndPrelastSum6,
            StringQueries.IsDigitSum13
        };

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

            //результат прошлого массива к новому не относится
            lbGroup.ItemsSource = null;
            tbGroup.Text = "Числа группы по убыванию";
            tbResult.Text = "";

            //первый вызов каждого запроса дольше (JIT, запуск потоков PLINQ),
            //поэтому он делается здесь на 10 000 строк, а не во время замера
            string[] part = strings.Take(10000).ToArray();
            foreach (Func<string, bool> condition in conditions)
            {
                StringQueries.Find(part, condition);
                StringQueries.ParallelFind(part, condition);
            }

            btFind.IsEnabled = true;
            btCompare.IsEnabled = true;
        }

        private void btFind_Click(object sender, RoutedEventArgs e)
        {
            Func<string, bool> condition = conditions[cbCondition.SelectedIndex];
            bool parallel = chbParallel.IsChecked == true;

            Stopwatch sw = Stopwatch.StartNew();
            string[] result = parallel
                ? StringQueries.ParallelFind(strings, condition)
                : StringQueries.Find(strings, condition);
            sw.Stop();

            tbResult.Text = $"{(parallel ? "PLINQ" : "LINQ")}, найдено {result.Length:N0}, время {sw.Elapsed.TotalMilliseconds:F2} мс";
            tbGroup.Text = $"{GetConditionName(cbCondition.SelectedIndex)}, найдено {result.Length:N0}";
            lbGroup.ItemsSource = result;
        }

        private void btCompare_Click(object sender, RoutedEventArgs e)
        {
            //по каждому условию два замера на одном массиве, сначала LINQ, потом PLINQ
            for (int i = 0; i < conditions.Length; i++)
            {
                Stopwatch sw = Stopwatch.StartNew();
                string[] linqResult = StringQueries.Find(strings, conditions[i]);
                sw.Stop();
                double linqTime = sw.Elapsed.TotalMilliseconds;

                sw.Restart();
                string[] plinqResult = StringQueries.ParallelFind(strings, conditions[i]);
                sw.Stop();
                double plinqTime = sw.Elapsed.TotalMilliseconds;

                //строки не стираются, после нового массива с другим N их можно сравнить с прошлыми
                lvCompare.Items.Add(new QueryTime
                {
                    Query = GetConditionName(i),
                    ArraySize = strings.Length.ToString("N0"),
                    Count = linqResult.Length.ToString("N0"),
                    LinqTime = linqTime.ToString("F2"),
                    PlinqTime = plinqTime.ToString("F2"),
                    Comparison = QueryTime.Compare(linqTime, plinqTime),
                    Same = linqResult.SequenceEqual(plinqResult) ? "да" : "нет"
                });
            }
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

        private string GetConditionName(int index)
        {
            return (cbCondition.Items[index] as ComboBoxItem)?.Content?.ToString() ?? "";
        }
    }
}
