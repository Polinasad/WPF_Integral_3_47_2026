using WPF_PLINQ.Classes;

namespace WPF_PLINQ.Tests
{
    public class QueryTimeTest
    {
        // Тест 11. Текст в столбце «PLINQ по сравнению с LINQ»: выигрыш и проигрыш
        [Fact]
        public void Compare_Shows_Win_And_Loss()
        {
            //Arrange (Подготовка)
            double linqTime = 40;
            double fastPlinq = 10;
            double slowPlinq = 100;

            //Act (Действия)
            string win = QueryTime.Compare(linqTime, fastPlinq);
            string loss = QueryTime.Compare(linqTime, slowPlinq);

            //Assert (Сравнение)
            Assert.StartsWith("в 4", win);
            Assert.EndsWith("раза в пользу PLINQ", win);
            Assert.StartsWith("в 2", loss);
            Assert.EndsWith("раза в пользу LINQ", loss);
        }
    }
}
