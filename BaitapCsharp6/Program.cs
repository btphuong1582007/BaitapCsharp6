using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // ===== Part 1 =====

    // 1. Tính trung bình
    static double Average(int[] arr) => arr.Average();

    // 2. Kiểm tra có chứa giá trị
    static bool ContainsValue(int[] arr, int value) => arr.Contains(value);

    // 3. Tìm index của phần tử
    static int FindIndex(int[] arr, int value) => Array.IndexOf(arr, value);

    // 4. Xóa phần tử
    static int[] RemoveElement(int[] arr, int value)
    {
        return arr.Where(x => x != value).ToArray();
    }

    // 5. Tìm max và min
    static (int max, int min) FindMaxMin(int[] arr)
    {
        return (arr.Max(), arr.Min());
    }

    // 6. Đảo ngược mảng
    static int[] ReverseArray(int[] arr)
    {
        int[] copy = (int[])arr.Clone();
        Array.Reverse(copy);
        return copy;
    }

    // 7. Tìm giá trị trùng lặp
    static List<int> FindDuplicates(int[] arr)
    {
        return arr.GroupBy(x => x)
                  .Where(g => g.Count() > 1)
                  .Select(g => g.Key)
                  .ToList();
    }

    // 8. Xóa phần tử trùng lặp
    static int[] RemoveDuplicates(int[] arr)
    {
        return arr.Distinct().ToArray();
    }

    // ===== Part 2 =====

    // Bubble Sort
    static void BubbleSort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - i - 1; j++)
            {
                if (arr[j] > arr[j + 1])
                {
                    int temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }

    // Linear Search trong câu
    static bool LinearSearch(string sentence, string word)
    {
        string[] words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        foreach (string w in words)
        {
            if (w.Equals(word, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    static void Main(string[] args)
    {
        // ===== Test Part 1 =====
        Random rnd = new Random();
        int[] arr = Enumerable.Range(0, 10).Select(_ => rnd.Next(1, 20)).ToArray();
        Console.WriteLine("Mảng ban đầu: " + string.Join(", ", arr));

        Console.WriteLine("1. Average = " + Average(arr));
        Console.WriteLine("2. Contains 5? " + ContainsValue(arr, 5));
        Console.WriteLine("3. Index of 5 = " + FindIndex(arr, 5));
        Console.WriteLine("4. Remove 5: " + string.Join(", ", RemoveElement(arr, 5)));
        var (max, min) = FindMaxMin(arr);
        Console.WriteLine($"5. Max = {max}, Min = {min}");
        Console.WriteLine("6. Reverse: " + string.Join(", ", ReverseArray(arr)));
        Console.WriteLine("7. Duplicates: " + string.Join(", ", FindDuplicates(arr)));
        Console.WriteLine("8. Remove duplicates: " + string.Join(", ", RemoveDuplicates(arr)));

        // ===== Test Part 2 =====
        Console.WriteLine("\nNhập 10 số nguyên:");
        int[] userArr = new int[10];
        for (int i = 0; i < 10; i++)
        {
            Console.Write($"Số {i + 1}: ");
            userArr[i] = int.Parse(Console.ReadLine());
        }
        BubbleSort(userArr);
        Console.WriteLine("Mảng sau khi Bubble Sort: " + string.Join(", ", userArr));

        Console.WriteLine("\nNhập một câu:");
        string sentence = Console.ReadLine();
        Console.WriteLine("Nhập một từ cần tìm:");
        string word = Console.ReadLine();
        Console.WriteLine("Kết quả tìm kiếm: " + LinearSearch(sentence, word));
    }
}
