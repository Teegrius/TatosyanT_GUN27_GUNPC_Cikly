using System;

namespace HomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Задание 1: первые 10 чисел Фибоначчи
            int a = 0, b = 1;
            Console.WriteLine("First 10 Fibonacci numbers:");
            for (int i = 0; i < 10; i++)
            {
                Console.Write(a + " ");
                int temp = a + b;
                a = b;
                b = temp;
            }
            Console.WriteLine("\n");

            // Задание 2: все четные числа от 2 до 20
            Console.WriteLine("Even numbers from 2 to 20:");
            for (int i = 2; i <= 20; i += 2)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine("\n");

            // Задание 3: таблица умножения от 1 до 5
            Console.WriteLine("Multiplication table 1-5:");
            for (int i = 1; i <= 5; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Console.Write((i * j).ToString().PadLeft(3));
                }
                Console.WriteLine();
            }
            Console.WriteLine();

            // Задание 4: ввод пароля с do-while
            string password = "qwerty";
            string input;
            do
            {
                Console.Write("Enter password: ");
                input = Console.ReadLine();
            } while (input != password);

            Console.WriteLine("Access granted!");
        }
    }
}
