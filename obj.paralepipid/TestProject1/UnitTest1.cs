using CalculatorApp;
using Xunit;

namespace CalculatorApp.Tests
{
    public class UnitTest1
    {
        [Fact]
        public void test1()
        {
            Calculator calc = new Calculator();
            double result = calc.ParallelepipedVolume(2, 3, 4);
            Assert.Equal(24, result);
        }

        [Fact]
        public void test2()
        {
            Calculator calc = new Calculator();
            double result = calc.ParallelepipedVolume(5, 0, 10);
            Assert.Equal(0, result);
        }

        [Theory]
        [InlineData(1, 1, 1, 1)]
        [InlineData(2, 3, 4, 24)]
        [InlineData(1.5, 2, 3, 9)]
        [InlineData(-2, 3, 4, -24)]
        public void test3_6(double length, double width, double height, double ozidanie)
        {
            Calculator calc = new Calculator();
            double result = calc.ParallelepipedVolume(length, width, height);
            Assert.Equal(ozidanie, result);
        }
    }
}