using System;
using System.Collections.Generic;

namespace DynamicalProgramming
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Решение задачи о рюкзаке (0-1) методом динамического программирования");
            Console.WriteLine("=============================================================");

            try
            {
                int n = ReadPositiveInt("Введите количество предметов: ");

                int capacity = ReadPositiveInt("Введите вместимость рюкзака: ");

                int[] weights = new int[n + 1];
                int[] values = new int[n + 1];

                for (int i = 1; i <= n; i++)
                {
                    Console.WriteLine($"\nПредмет {i}:");
                    weights[i] = ReadPositiveInt("  Вес: ");
                    values[i] = ReadNonNegativeInt("  Стоимость: ");
                }

                Console.Write("\nВывести таблицу динамического программирования? (y/n): ");
                bool printTable = Console.ReadLine()?.Trim().ToLower() == "y";

                KnapsackSolver solver = new KnapsackSolver();
                var (maxValue, chosenItems) = solver.Solve(capacity, weights, values, printTable);

                Console.WriteLine("\nРезультат:");
                Console.WriteLine($"Максимальная стоимость: {maxValue}");
                if (chosenItems.Count > 0)
                {
                    Console.Write("Выбранные предметы: ");
                    Console.WriteLine(string.Join(", ", chosenItems));

                    int totalWeight = 0;
                    foreach (int idx in chosenItems)
                        totalWeight += weights[idx];
                    Console.WriteLine($"Общий вес: {totalWeight}");
                }
                else
                {
                    Console.WriteLine("Ни один предмет не помещается в рюкзак.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value > 0)
                    return value;
                Console.WriteLine("Ошибка: введите положительное целое число.");
            }
        }

        static int ReadNonNegativeInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= 0)
                    return value;
                Console.WriteLine("Ошибка: введите неотрицательное целое число.");
            }
        }
    }
}