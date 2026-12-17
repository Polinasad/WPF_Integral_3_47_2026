using WPF_PLINQ.Classes;

namespace WPF_PLINQ.Tests
{
    public class StringQueriesTest
    {
        
        private readonly string[] numbers =
        {
            "1242", "2111", "999", "0", "7", "-1242", "49", "94", "1336", "9301",
            "434", "4321", "1052", "12345", "-58"
        };

        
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

       
