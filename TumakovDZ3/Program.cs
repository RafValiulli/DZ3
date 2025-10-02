using System;
namespace TumakovDZ3
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            // Определить день и месяц года по номеру от 1 до 365, без проверок.
            Console.WriteLine("Упражнение 4.1");
            Console.Write("Введите номер дня в году: ");
            int days = int.Parse(Console.ReadLine());
            int[] daysMonth = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] months = { "Января", "Февраля", "Марта", "Апреля", "Мая", "Июня", "Июля", "Августа", "Сентября", "Октября", "Ноября", "Декабря" };
            int monthIndex = 0;
            while (days > daysMonth[monthIndex])
            {
                days -= daysMonth[monthIndex];
                monthIndex = monthIndex + 1;
            }
            Console.WriteLine($"Это {days} {months[monthIndex]}.");

            // Добавить к задаче проверку числа. Если число меньше 1 или больше 365, вывести на экран ошибку.
            Console.WriteLine("Упражнение 4.2");
            Console.Write("Введите номер дня в году: ");
            int days1 = int.Parse(Console.ReadLine());
            int[] daysMonth1 = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
            string[] months1 = { "Января", "Февраля", "Марта", "Апреля", "Мая", "Июня", "Июля", "Августа", "Сентября", "Октября", "Ноября", "Декабря" };
            int monthIndex1 = 0;
            if (days1 < 1 || days1 > 365)
            {
            Console.WriteLine("Ошибка: введённый номер дня должен быть в диапазоне от 1 до 365.");
            }
            else
            {
                while (days1 > daysMonth1[monthIndex1])
                {
                    days1 -= daysMonth1[monthIndex1];
                    monthIndex1 = monthIndex1 + 1;
                }
                Console.WriteLine($"Это {days1} {months1[monthIndex1]}.");
            }

            // Добавить к задаче проверку на високосный год. Високосный - делится, но если делится на 100, это не високосный. Однако, если на 400, это високосный.
            Console.WriteLine("Домашнее задание 4.1");
            Console.Write("Введите номер дня в году: ");
            int days2 = int.Parse(Console.ReadLine());
            Console.Write("Введите год: ");
            int year = int.Parse(Console.ReadLine());
            int proverka = 0;
            if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0)
                    {
                        proverka = 1;
                    }
                    else
                    {
                        proverka = 0;
                    }
                }
                else
                {
                    proverka = 1;
                }
            }
            else
            {
                proverka = 0;
            }
            if (proverka == 0)
            {
                int[] daysMonth2 = { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] months2 = { "Января", "Февраля", "Марта", "Апреля", "Мая", "Июня", "Июля", "Августа", "Сентября", "Октября", "Ноября", "Декабря" };
                int monthIndex2 = 0;
                if (days2 < 1 || days2 > 365)
                {
                    Console.WriteLine("Ошибка: введённый номер дня должен быть в диапазоне от 1 до 365.");
                }
                else
                {
                    while (days2 > daysMonth2[monthIndex2])
                    {
                        days2 -= daysMonth2[monthIndex2];
                        monthIndex2 = monthIndex2 + 1;
                    }
                    Console.WriteLine($"Это {days2} {months2[monthIndex2]}.");
                }
            }
            else
            {
                int[] daysMonth2 = { 31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
                string[] months2 = { "Января", "Февраля", "Марта", "Апреля", "Мая", "Июня", "Июля", "Августа", "Сентября", "Октября", "Ноября", "Декабря" };
                int monthIndex2 = 0;
                if (days2 < 1 || days2 > 366)
                {
                    Console.WriteLine("Ошибка: введённый номер дня должен быть в диапазоне от 1 до 366.");
                }
                else
                {
                    while (days2 > daysMonth2[monthIndex2])
                    {
                        days2 -= daysMonth2[monthIndex2];
                        monthIndex2 = monthIndex2 + 1;
                    }
                    Console.WriteLine($"Это {days2} {months2[monthIndex2]}.");
                }
            }
        }
    }
}
