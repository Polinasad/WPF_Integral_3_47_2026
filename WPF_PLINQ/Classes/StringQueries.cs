namespace WPF_PLINQ.Classes
{
    internal class StringQueries
    {
        //LINQ: строки массива проверяются по очереди в одном потоке
        public static string[] Find(string[] strings, Func<string, bool> condition)
        {
            return strings
                .Where(condition)
                .OrderByDescending(s => int.Parse(s)) //сравниваются числа, строки "999" и "2111" по символам встали бы наоборот
                .ToArray();
        }

        //PLINQ: запрос тот же, после AsParallel() число потоков выбирает .NET, у каждого потока свой кусок массива
        public static string[] ParallelFind(string[] strings, Func<string, bool> condition)
        {
            return strings
                .AsParallel()
                .Where(condition)
                .OrderByDescending(s => int.Parse(s))
                .ToArray();
        }

        //запрос 1: четные, достаточно посмотреть на последнюю цифру
        public static bool IsEven(string s)
        {
            string digits = DigitsOf(s);
            return (digits[digits.Length - 1] - '0') % 2 == 0;
        }

        //запрос 2: нечетные
        public static bool IsOdd(string s)
        {
            string digits = DigitsOf(s);
            return (digits[digits.Length - 1] - '0') % 2 != 0;
        }

        //запрос 3: вторая цифра + предпоследняя цифра = 6, в задании только числа длиннее 3 цифр
        public static bool IsSecondAndPrelastSum6(string s)
        {
            string digits = DigitsOf(s);
            return digits.Length > 3
                && (digits[1] - '0') + (digits[digits.Length - 2] - '0') == 6;
        }

        //запрос 4: все цифры в сумме дают 13
        //сумма цифр через Sum по символам
        public static bool IsDigitSum13(string s)
        {
            string digits = DigitsOf(s);
            return digits.Sum(c => c - '0') == 13;
        }

        //строка без минуса впереди
        private static string DigitsOf(string s)
        {
            return s.StartsWith('-') ? s.Substring(1) : s;
        }
    }
}
