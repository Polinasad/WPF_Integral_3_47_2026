using WPF_PLINQ.Classes;

namespace WPF_PLINQ.Tests
{
    public class StringQueriesTest
    {
        //массив для тестов 1-4: обычные числа и два отрицательных
        private readonly string[] numbers =
        {
            "1242", "2111", "999", "0", "7", "-1242", "49", "94", "1336", "9301",
            "434", "4321", "1052", "12345", "-58"
        };

        // Тест 1. Запрос 1: четные числа по убыванию
        [Fact]
        public void Even_Return_Correct_Answer()
        {
            //Arrange (Подготовка)
            string[] expectedResult = { "1336", "1242", "1052", "434", "94", "0", "-58", "-1242" };

            //Act (Действия)
            string[] linqResult = StringQueries.Find(numbers, StringQueries.IsEven);
            string[] plinqResult = StringQueries.ParallelFind(numbers, StringQueries.IsEven);

            //Assert (Сравнение)
            Assert.Equal(expectedResult, linqResult);
            Assert.Equal(expectedResult, plinqResult);
        }

        // Тест 2. Запрос 2: нечетные числа по убыванию
        [Fact]
        public void Odd_Return_Correct_Answer()
        {
            //Arrange (Подготовка)
            string[] expectedResult = { "12345", "9301", "4321", "2111", "999", "49", "7" };

            //Act (Действия)
            string[] linqResult = StringQueries.Find(numbers, StringQueries.IsOdd);
            string[] plinqResult = StringQueries.ParallelFind(numbers, StringQueries.IsOdd);

            //Assert (Сравнение)
            Assert.Equal(expectedResult, linqResult);
            Assert.Equal(expectedResult, plinqResult);
        }

        // Тест 3. Запрос 3: вторая + предпоследняя цифра = 6, "1242" подходит (2 + 4), трехзначное "434" нет
        [Fact]
        public void Second_Prelast_Sum_6_Return_Correct_Answer()
        {
            //Arrange (Подготовка)
            string[] expectedResult = { "12345", "1336", "1242", "-1242" };

            //Act (Действия)
            string[] linqResult = StringQueries.Find(numbers, StringQueries.IsSecondAndPrelastSum6);
            string[] plinqResult = StringQueries.ParallelFind(numbers, StringQueries.IsSecondAndPrelastSum6);

            //Assert (Сравнение)
            Assert.Equal(expectedResult, linqResult);
            Assert.Equal(expectedResult, plinqResult);
        }

        // Тест 4. Запрос 4: сумма всех цифр = 13 (49, 94, 1336, 9301, -58)
        [Fact]
        public void Digit_Sum_13_Return_Correct_Answer()
        {
            //Arrange (Подготовка)
            string[] expectedResult = { "9301", "1336", "94", "49", "-58" };

            //Act (Действия)
            string[] linqResult = StringQueries.Find(numbers, StringQueries.IsDigitSum13);
            string[] plinqResult = StringQueries.ParallelFind(numbers, StringQueries.IsDigitSum13);

            //Assert (Сравнение)
            Assert.Equal(expectedResult, linqResult);
            Assert.Equal(expectedResult, plinqResult);
        }

        // Тест 5. Запрос 3 только для чисел более чем из 3 цифр: у "434" и "135" сумма средней цифры с собой 6, но они не подходят
        [Fact]
        public void Three_Digits_Not_In_Query_3()
        {
            //Arrange (Подготовка)
            string threeDigits1 = "434";
            string threeDigits2 = "135";
            string fourDigits = "1242";

            //Act (Действия)
            bool result1 = StringQueries.IsSecondAndPrelastSum6(threeDigits1);
            bool result2 = StringQueries.IsSecondAndPrelastSum6(threeDigits2);
            bool result3 = StringQueries.IsSecondAndPrelastSum6(fourDigits);

            //Assert (Сравнение)
            Assert.False(result1);
            Assert.False(result2);
            Assert.True(result3);
        }

        // Тест 6. Минус цифрой не считается: "-124" это 3 цифры, "-49" сумма цифр 13
        [Fact]
        public void Minus_Is_Not_Digit()
        {
            //Arrange (Подготовка)
            string negative3 = "-124";
            string negative49 = "-49";

            //Act (Действия)
            bool query3 = StringQueries.IsSecondAndPrelastSum6(negative3);
            bool query4 = StringQueries.IsDigitSum13(negative49);
            bool odd = StringQueries.IsOdd(negative49);

            //Assert (Сравнение)
            Assert.False(query3);
            Assert.True(query4);
            Assert.True(odd);
        }

        // Тест 7. Сортировка по убыванию числа, а не строки: "999" стоит ниже "2111"
        [Fact]
        public void Sort_By_Number_Not_By_String()
        {
            //Arrange (Подготовка)
            string[] unsorted = { "999", "2111", "9", "1242", "10000" };
            string[] expectedResult = { "10000", "2111", "1242", "999", "9" };

            //Act (Действия)
            //условие s => true пропускает все строки, проверяется только сортировка
            string[] linqResult = StringQueries.Find(unsorted, s => true);
            string[] plinqResult = StringQueries.ParallelFind(unsorted, s => true);

            //Assert (Сравнение)
            Assert.Equal(expectedResult, linqResult);
            Assert.Equal(expectedResult, plinqResult);
        }

        // Тест 8. На большом случайном массиве Find и ParallelFind выдают одно и то же по всем четырем условиям
        [Fact]
        public void Find_And_ParallelFind_Agree()
        {
            //Arrange (Подготовка)
            //Random(1111) при каждом запуске теста дает одни и те же 150 000 строк
            string[] randomNumbers = NumberGenerator.Generate(150000, 0, 1000000, new Random(1111));
            Func<string, bool>[] conditions =
            {
                StringQueries.IsEven,
                StringQueries.IsOdd,
                StringQueries.IsSecondAndPrelastSum6,
                StringQueries.IsDigitSum13
            };

            foreach (Func<string, bool> condition in conditions)
            {
                //Act (Действия)
                string[] linqResult = StringQueries.Find(randomNumbers, condition);
                string[] plinqResult = StringQueries.ParallelFind(randomNumbers, condition);

                //Assert (Сравнение)
                Assert.Equal(linqResult, plinqResult);
            }
        }
    }
}
