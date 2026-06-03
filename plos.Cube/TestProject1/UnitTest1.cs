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
            double result = calc.CubeVolume(3);
            Assert.Equal(27, result);
        }

        [Fact]
        public void test2()
        {
            Calculator calc = new Calculator();
            double result = calc.CubeVolume(2.5);
            Assert.Equal(15.625, result);
        }

        [Fact]
        public void test3()
        {
            Calculator calc = new Calculator();
            double result = calc.CubeVolume(0);
            Assert.Equal(0, result);
        }

        [Fact]
        public void test4()
        {
            Calculator calc = new Calculator();
            double result = calc.CubeVolume(-2);
            Assert.Equal(-8, result);
        }

        [Theory]
        [InlineData(1, 1)]
        [InlineData(2, 8)]
        [InlineData(3, 27)]
        [InlineData(4, 64)]
        [InlineData(5, 125)]
        [InlineData(1.5, 3.375)]
        [InlineData(0.5, 0.125)]
        [InlineData(-3, -27)]
        public void test5_12(double side, double ozidanie)
        {
            Calculator calc = new Calculator();
            double result = calc.CubeVolume(side);
            Assert.Equal(ozidanie, result);
        }
    }
}