namespace WPF_PLINQ.Classes
{
    //строка таблицы «История сравнений»
    public class QueryTime
    {
        public string Query { get; set; } = "";
        public string ArraySize { get; set; } = "";
        public string Count { get; set; } = "";
        public string LinqTime { get; set; } = "";
        public string PlinqTime { get; set; } = "";
        public string Comparison { get; set; } = "";
        public string Same { get; set; } = "";

        //текст для столбца «PLINQ по сравнению с LINQ»
        public static string Compare(double linqTime, double plinqTime)
        {
            //на маленьком массиве замер почти 0 мс, делить на такое число нельзя
            if (linqTime < 0.001 || plinqTime < 0.001)
                return "замер ниже точности";

            double ratio = plinqTime / linqTime; //какую долю от времени LINQ занял PLINQ

            //до 10 % замеры от запуска к запуску и так расходятся
            if (ratio > 0.9 && ratio < 1.1)
                return "разница меньше 10 %";

            if (ratio < 1)
                return $"в {1 / ratio:F1} раза в пользу PLINQ";

            return $"в {ratio:F1} раза в пользу LINQ";
        }
    }
}
