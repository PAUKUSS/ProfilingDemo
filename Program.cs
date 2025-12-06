using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace ProfilingDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Profiling demo (.NET 8) ===");
            Console.WriteLine("1 - Sort scenario");
            Console.WriteLine("2 - Collections scenario");
            Console.WriteLine("3 - File IO scenario");
            Console.WriteLine("4 - Run all scenarios");
            Console.WriteLine("0 - Exit");

            while (true)
            {
                Console.Write("Choose option: ");
                var key = Console.ReadLine();

                switch (key)
                {
                    case "1":
                        SortScenario();
                        break;
                    case "2":
                        CollectionsScenario();
                        break;
                    case "3":
                        FileScenario();
                        break;
                    case "4":
                        SortScenario();
                        CollectionsScenario();
                        FileScenario();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Unknown option.");
                        break;
                }
            }
        }

        // СОРТИРОВКА
        private static void SortScenario()
        {
            Console.WriteLine("\n--- Sort scenario ---");

            int size = 8000;
            int[] data = GenerateRandomArray(size, seed: 42);

            var sw = Stopwatch.StartNew();
            SlowBubbleSort(data);
            sw.Stop();

            Console.WriteLine($"Bubble sort for {size} items took {sw.ElapsedMilliseconds} ms");
        }

        private static int[] GenerateRandomArray(int size, int seed)
        {
            var rnd = new Random(seed);
            var arr = new int[size];
            for (int i = 0; i < size; i++)
                arr[i] = rnd.Next();
            return arr;
        }

        private static void SlowBubbleSort(int[] array)
        {
            int n = array.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        (array[j], array[j + 1]) = (array[j + 1], array[j]);
                    }
                }
            }
        }

        // КОЛЛЕКЦИИ
        private static void CollectionsScenario()
        {
            Console.WriteLine("\n--- Collections scenario ---");

            var sw = Stopwatch.StartNew();

            var list = new List<int>();
            for (int i = 0; i < 200_000; i++)
            {
                list.Insert(0, i); // специально неэффективно
            }

            int sum = 0;
            foreach (var x in list)
                sum += x;

            var dict = new Dictionary<int, string>();
            foreach (var x in list)
                dict[x] = x.ToString();

            int found = 0;
            for (int i = 0; i < 100_000; i++)
            {
                if (dict.TryGetValue(i, out _))
                    found++;
            }

            sw.Stop();

            Console.WriteLine($"List count: {list.Count}, dict count: {dict.Count}");
            Console.WriteLine($"Sum: {sum}, found in dict: {found}");
            Console.WriteLine($"Collections scenario took {sw.ElapsedMilliseconds} ms");
        }

        // FILE I/O
        private static void FileScenario()
        {
            Console.WriteLine("\n--- File IO scenario ---");

            string dir = Path.Combine(Path.GetTempPath(), "ProfilingDemoFiles");
            Directory.CreateDirectory(dir);

            string fileName = $"test_data_{Guid.NewGuid():N}.txt";
            string filePath = Path.Combine(dir, fileName);

            var sw = Stopwatch.StartNew();

            using (var fs = new FileStream(
                       filePath,
                       FileMode.Create,
                       FileAccess.Write,
                       FileShare.ReadWrite))
            using (var writer = new StreamWriter(fs))
            {
                for (int i = 0; i < 20_000; i++)
                {
                    string line = $"Line {i} - some text {Guid.NewGuid()}";
                    writer.WriteLine(line);
                }
            }

            string allText;
            using (var fsRead = new FileStream(
                       filePath,
                       FileMode.Open,
                       FileAccess.Read,
                       FileShare.ReadWrite))
            using (var reader = new StreamReader(fsRead))
            {
                allText = reader.ReadToEnd();
            }

            var lines = allText.Split(
                Environment.NewLine,
                StringSplitOptions.RemoveEmptyEntries);

            sw.Stop();

            Console.WriteLine($"File: {filePath}");
            Console.WriteLine($"Lines: {lines.Length}");
            Console.WriteLine($"File scenario took {sw.ElapsedMilliseconds} ms");
        }
    }
}
