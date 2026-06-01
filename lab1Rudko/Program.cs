using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LabWork1_Variant15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("=== ЗАВДАННЯ 1: Списки ===");
            Task1();

            Console.WriteLine("\n=== ЗАВДАННЯ 2: Словники та JSON ===");
            Task2();

            Console.WriteLine("\n=== ЗАВДАННЯ 3: LINQ ===");
            Task3();

            Console.ReadLine();
        }

        static void Task1()
        {
            // Генеруємо тестовий список чисел від 1 до 23
            List<int> numbers = Enumerable.Range(1, 23).ToList();
            int N = 5; // Кількість елементів в рядку

            Console.WriteLine($"Список розбитий по {N} елементів 'змійкою/спіраллю':");

            for (int i = 0; i < numbers.Count; i += N)
            {
                // Беремо N елементів починаючи з індексу i
                var chunk = numbers.Skip(i).Take(N).ToList();

                int rowNumber = i / N;

                // Якщо рядок непарний (1, 3, 5...), виводимо його задом наперед
                if (rowNumber % 2 != 0)
                {
                    chunk.Reverse();
                }

                // Форматований вивід рядка
                Console.WriteLine(string.Join("\t", chunk));
            }
        }

        static void Task2()
        {
            // Масив словників
            var users = new List<Dictionary<string, object>>
            {
                new Dictionary<string, object> { { "id", 1 }, { "success", true }, { "name", "Oleh" } },
                new Dictionary<string, object> { { "id", 2 }, { "success", false }, { "name", "Roma" } },
                new Dictionary<string, object> { { "id", 3 }, { "success", true }, { "name", "Sasha" } }
            };

            int successCount = 0;

            // Пошук кількості success == true
            foreach (var user in users)
            {
                if (user.TryGetValue("success", out object? successValue))
                {
                    if (successValue is bool isSuccess && isSuccess == true)
                    {
                        successCount++;
                    }
                }
            }

            Console.WriteLine($"Кількість словників, де success == True: {successCount}");

            // Записуємо результат у JSON
            var resultDict = new Dictionary<string, int>
            {
                { "SuccessTrueCount", successCount }
            };

            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(resultDict, jsonOptions);

            string filePath = "task2_result.json";
            File.WriteAllText(filePath, jsonString);

            Console.WriteLine($"Результат успішно збережено у файл {filePath}");
            Console.WriteLine("Вміст JSON файлу:");
            Console.WriteLine(jsonString);
        }

        static void Task3()
        {
            // Тестова послідовність з повтореннями, парними, непарними та від'ємними числами
            List<int> sequence = new List<int> { 1, 2, 3, 1, 4, 5, 5, 8, 9, 3, -7, 2, -7 };

            Console.WriteLine("Вихідна послідовність:");
            Console.WriteLine(string.Join(", ", sequence));

            // LINQ запит:
            var result = sequence
                .Where(x => x % 2 != 0)
                .Distinct()
                .ToList();

            Console.WriteLine("\nНепарні числа без дублікатів (зі збереженням порядку):");
            Console.WriteLine(string.Join(", ", result));
        }
    }
}