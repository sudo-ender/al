using System;
using static System.Console;

namespace CalculatorApp
{
    public class Calculator
    {
        public double RectangleArea(double a, double b)
        {
            return a * b;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            try
            {
                WriteLine(" Площадь прямоугольника ");
                WriteLine("Введите ширину: ");
                double a = Convert.ToDouble(ReadLine());

                WriteLine("Введите высоту: ");
                double b = Convert.ToDouble(ReadLine());

                double area = calc.RectangleArea(a, b);
                WriteLine($"Площадь прямоугольника {a} * {b} = {area}");
            }
            catch
            {
                WriteLine("Ошибка. Введите число.");
            }
        }
    }
}