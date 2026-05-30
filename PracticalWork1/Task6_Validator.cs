using System;

namespace PracticalWork1
{
    class Task6_Validator
    {
        delegate bool Validator(string text);

        static Validator GetValidator(int minLength)
        {
            return (text) => text.Length >= minLength;
        }

        public static void Run()
        {
            Console.WriteLine("\nЗавдання 6:");

            Validator passwordValidator = GetValidator(8);
            Validator loginValidator = GetValidator(3);

            Console.Write("Введіть пароль: ");
            string password = Console.ReadLine();

            Console.Write("Введіть логін: ");
            string login = Console.ReadLine();

            Console.WriteLine(passwordValidator(password));
            Console.WriteLine(loginValidator(login));
        }
    }
}