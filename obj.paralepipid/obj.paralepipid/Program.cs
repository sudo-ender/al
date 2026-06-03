using System;
using static System.Console;

namespace CalculatorApp
{
    public class Calculator
    {
        public double ParallelepipedVolume(double length, double width, double height)
        {
            return length * width * height;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();

            try
            {
                WriteLine("Объем параллепипеда");
                WriteLine("Введите длину: ");
                double length = Convert.ToDouble(ReadLine());

                WriteLine("Введите ширину: ");
                double width = Convert.ToDouble(ReadLine());

                WriteLine("Введите высоту: ");
                double height = Convert.ToDouble(ReadLine());

                double volume = calc.ParallelepipedVolume(length, width, height);
                WriteLine($"Объем параллелепипеда {length} × {width} × {height} = {volume}");
            }
            catch
            {
                WriteLine("Ошибка. Введите число.");
            }
        }
    }
}