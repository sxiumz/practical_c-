using System;

namespace PracticalWork1
{
    class Task1_Calculator
    {
        delegate double MathOperation(double a, double b);

        static double Add(double a, double b) => a + b;
        static double Subtract(double a, double b) => a - b;
        static double Multiply(double a, double b) => a * b;

        static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Ділення на 0!");
                return 0;
            }
            return a / b;
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 1:");

            MathOperation op;

            op = Add;
            Console.WriteLine(op(5, 3));

            op = Subtract;
            Console.WriteLine(op(5, 3));

            op = Multiply;
            Console.WriteLine(op(5, 3));

            op = Divide;
            Console.WriteLine(op(5, 3));
        }
    }
}