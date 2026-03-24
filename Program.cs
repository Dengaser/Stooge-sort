using System;
using System.Diagnostics;
using System.IO;
using System.Linq;

class StoogeSortLab
{
    static long iterations = 0;

    static void Main()
    {
        int[] sizes = GenerateSizes(100, 10000, 50); // Генерируем размеры от 100 до 10 000 [cite: 7]
        PrepareDataFiles(sizes);

        Console.WriteLine("Размер;Время(мс);Итерации");
        foreach (int size in sizes)
        {
            int[] array = ReadDataFromFile(size); // Считывание данных перед выполнением [cite: 8]

            iterations = 0;
            Stopwatch sw = Stopwatch.StartNew();

            
            StoogeSort(array, 0, array.Length - 1);

            sw.Stop();
            Console.WriteLine($"{size};{sw.ElapsedMilliseconds};{iterations}");
        }
    }

    static void StoogeSort(int[] L, int i, int j)
    {
        iterations++; // Считаем количество вызовов/итераций [cite: 11]
        if (L[i] > L[j])
        {
            (L[i], L[j]) = (L[j], L[i]);
        }

        if (j - i + 1 > 2)
        {
            int t = (j - i + 1) / 3;
            StoogeSort(L, i, j - t);      // Первые 2/3
            StoogeSort(L, i + t, j);      // Последние 2/3
            StoogeSort(L, i, j - t);      // Снова первые 2/3
        }
    }

    
    static void PrepareDataFiles(int[] sizes)
    {
        Random rng = new Random();
        if (!Directory.Exists("data")) Directory.CreateDirectory("data");
        foreach (int size in sizes)
        {
            var data = Enumerable.Range(0, size).Select(_ => rng.Next(0, 100000)).ToArray();
            File.WriteAllLines($"data/input_{size}.txt", data.Select(x => x.ToString()));
        }
    }

    static int[] ReadDataFromFile(int size)
    {
        return File.ReadAllLines($"data/input_{size}.txt").Select(int.Parse).ToArray();
    }

    static int[] GenerateSizes(int min, int max, int count)
    {
        int step = (max - min) / (count - 1);
        return Enumerable.Range(0, count).Select(i => min + i * step).ToArray();
    }
}