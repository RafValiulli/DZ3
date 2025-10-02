using System;
using Enum4;
namespace FileDZ3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Определить, является ли последовательность упорядоченной по возрастанию.
            Console.WriteLine("Задание 1");
            int[] number = new int[10];
            Console.WriteLine("Введите последовательность из 10 чисел:");
            for (int i = 0; i < 10; i++)
            {
                Console.Write($"Число {i + 1}: ");
                number[i] = int.Parse(Console.ReadLine());
            }
            bool sequence = true;
            int index = 0;
            for (int i = 1; i < 10; i++)
            {
                if (number[i] <= number[i - 1])
                {
                    sequence = false;
                    index = i + 1;
                    break;
                }
            }
            if (sequence)
            {
                Console.WriteLine("Последовательность упорядочена по возрастанию.");
            }
            else
            {
                Console.WriteLine($"Последовательность не упорядочена по возрастанию. Нарушение начинается с числа под номером {index}.");
            }
            Console.WriteLine("\n");

            // Определить достоинство карты по порядковому номеру от 6 до 14.
            Console.WriteLine("Задание 2");
            try
            {
                Console.Write("Введите номер карты от 6 до 14:");
                int k = int.Parse(Console.ReadLine());

                if (k < 6 || k > 14)
                {
                    Console.WriteLine("Ошибка: введёное число должно быть от 6 до 14");
                }
                else
                {
                    string[] cards = { "шестёрка", "семёрка", "восьмёрка", "девятка", "десятка", "валет", "дама", "король", "туз" };
                    Console.WriteLine($"Ваша карта - {cards[k - 6]}");
                }
            }
            catch (Exception) // Ошибки
            {
                Console.WriteLine("Произошла ошибка");
            }
            finally
            {
                Console.WriteLine("\n");
            }

            // Вывести данные исходя из таблицы.
            Console.WriteLine("Задание 3");
            Console.WriteLine(" Jabroni\t\tPatron Tequila \n School Counselor\tAnything with Alcohol \n Programmer\t\tHipster Craft Beer \n Bike Gang Member\tMoonshine \n Politician\t\tYour tax dollars \n Rapper\t\t\tCristal");
            Console.Write("Введите строку из левого столбца таблицы:");
            string text = Console.ReadLine();
            switch (text.ToLower())
            {
                case "jabroni":
                    Console.WriteLine("Patron Tequlla");
                    break;
                case "school counselor":
                    Console.WriteLine("Anything with Alcohol");
                    break;
                case "programmer":
                    Console.WriteLine("Hipster Craft Beer");
                    break;
                case "bike gang member":
                    Console.WriteLine("Moonshine");
                    break;
                case "politician":
                    Console.WriteLine("Your tax dollars");
                    break;
                case "rapper":
                    Console.WriteLine("Cristal");
                    break;
                default:
                    Console.WriteLine("Beer");
                    break;
            }
            Console.WriteLine("\n");

            // Определить название дня недели по порядковому номеру.
            Console.WriteLine("Задание 4");
            Console.WriteLine("Введите порядковый номер дня недели (от 1 до 7):");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int dayNumber))
            {
                if ( dayNumber < 1 || dayNumber > 7 )
                {
                    Console.WriteLine("Ошибка: введённый номер дня недели должен быть в диапазоне от 1 до 7.");
                }
                else
                {
                    DayWeek day = (DayWeek)dayNumber;
                    Console.WriteLine($"Выбранный день недели: {day}");
                }
            }
            else
            {
                Console.WriteLine("Ошибка. Введите целое число.");
            }
            Console.WriteLine("\n");

            // найти количество кукол, которое положили в сумку.
            Console.WriteLine("Задание 5");
            string[] toys = new string[]
            {
                "Toy Bear",
                "Hello Kitty",
                "Toy Car",
                "Barbie doll",
                "Lego Bricks",
                "Train Set",
                "Toy Cat",
            };
            int count = 0;
            foreach (string toy in toys)
            {
                Console.Write($"Проверяем: {toy}");
                if (toy == "Hello Kitty" || toy == "Barbie doll")
                {
                    count = count + 1;
                    Console.WriteLine("  - Это кукла. Положим в сумку.");
                }
                else
                {
                    Console.WriteLine("  - Это не кукла.");
                }
            }
            Console.WriteLine($"В сумке {count} кукол.");
        }
    }
}

