namespace WPF_PLINQ.Classes
{
    internal class NumberGenerator
    {
        //count строк, в каждой случайное целое от from до to (to тоже может выпасть)
        public static string[] Generate(int count, int from, int to, Random rnd)
        {
            string[] strings = new string[count];

            //один объект Random на весь цикл, заполнение в одном потоке
            for (int i = 0; i < count; i++)
                strings[i] = rnd.Next(from, to + 1).ToString(); //"1242", "2111" и т.д.

            return strings;
        }
    }
}
