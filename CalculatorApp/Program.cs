using System;
using CalculationLib;

namespace CalculatorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            DoubleOperation calc = new DoubleOperation();

            double a = 25;
            double b = 4;

            Console.WriteLine("Проверка работы");
            Console.WriteLine("a = " + a);
            Console.WriteLine("b = " + b);

            Console.WriteLine("Сложение: " + calc.Plus(a, b));
            Console.WriteLine("Вычитание: " + calc.Minus(a, b));
            Console.WriteLine("Умножение: " + calc.Multiply(a, b));
            Console.WriteLine("Деление: " + calc.Divide(a, b));

            Console.WriteLine("Нажмите на любую клавишу");
            Console.ReadKey();
        }
    }
}

