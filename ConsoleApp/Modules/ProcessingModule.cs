using System;

namespace ConsoleApp.Modules
{
    public static class ProcessingModule
    {
        public static bool IsEven(int n) => n % 2 == 0;

        public static int MaxElement(int[] arr)
        {
            int max = arr[0];
            foreach (var item in arr)
                if (item > max) max = item;
            return max;
        }

        public static void PrintResults(int n, int[] arr)
        {
            Console.WriteLine($"Число {n} {(IsEven(n) ? "чётное" : "нечётное")}");
            Console.WriteLine($"Максимальный элемент массива: {MaxElement(arr)}");
        }
    }
}