using System;
using static System.Console;

namespace CalculatorApp
{
    public class Calculator
    {
        public double RectangleArea(double width, double height)
        {
            return width * height;
        }

        public double CubeVolume(double side)
        {
            return side * side * side;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            try
            {
                WriteLine("Объем куба");
                WriteLine("Введите сторону куба: ");
                double side = Convert.ToDouble(ReadLine());

                double volume = calc.CubeVolume(side);
                WriteLine($"Объем куба со стороной {side} = {volume}");
            }
            catch
            {
                WriteLine("Ошибка. Введите число.");
            }
        }
    }
}