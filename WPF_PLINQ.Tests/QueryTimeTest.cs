using WPF_PLINQ.Classes;

namespace WPF_PLINQ.Tests
{
    public class QueryTimeTest
    {
        // Тест 11. Текст в столбце «PLINQ по сравнению с LINQ»: выигрыш, проигрыш и почти равное время
        [Fact]
        public void Compare_Shows_Win_Loss_And_Equal()
        {
            //Arrange (Подготовка)
            double linqTime = 40;
            double fastPlinq = 10;
            double slowPlinq = 100;
            double samePlinq = 41;

            //Act (Действия)
            string win = QueryTime.Compare(linqTime, fastPlinq);
            string loss = QueryTime.Compare(linqTime, slowPlinq);
            string same = QueryTime.Compare(linqTime, samePlinq);

            //Assert (Сравнение)
            Assert.StartsWith("в 4", win);
            Assert.EndsWith("раза в пользу PLINQ", win);
            Assert.StartsWith("в 2", loss);
            Assert.EndsWith("раза в пользу LINQ", loss);
            Assert.Equal("разница меньше 10 %", same);
        }
    }
}
