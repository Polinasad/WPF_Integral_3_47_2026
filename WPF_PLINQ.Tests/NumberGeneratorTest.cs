using WPF_PLINQ.Classes;

namespace WPF_PLINQ.Tests
{
    public class NumberGeneratorTest
    {
        // Тест 9. Строк столько, сколько просили, числа не выходят за [from; to], ведущих нулей нет
        [Fact]
        public void Generator_Makes_N_Strings_Within_Range()
        {
            //Arrange (Подготовка)
            int count = 1000;
            int from = 10;
            int to = 20;

            //Act (Действия)
            string[] strings = NumberGenerator.Generate(count, from, to, new Random(7));

            //Assert (Сравнение)
            Assert.Equal(count, strings.Length);
            Assert.All(strings, s =>
            {
                int value = int.Parse(s);
                Assert.InRange(value, from, to);
                Assert.Equal(value.ToString(), s);
            });
        }

        // Тест 10. В случайном массиве из 30 000 чисел от 100 до 700 000 группы 3 и 4 не пустые
        [Fact]
        public void Groups_3_And_4_Exist_For_Random_Array()
        {
            //Arrange (Подготовка)
            string[] strings = NumberGenerator.Generate(30000, 100, 700000, new Random(4703));

            //Act (Действия)
            string[] query3 = StringQueries.Find(strings, StringQueries.IsSecondAndPrelastSum6);
            string[] query4 = StringQueries.Find(strings, StringQueries.IsDigitSum13);

            //Assert (Сравнение)
            Assert.NotEmpty(query3);
            Assert.NotEmpty(query4);
        }
    }
}
