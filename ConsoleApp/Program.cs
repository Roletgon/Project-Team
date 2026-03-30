using ConsoleApp.Modules;
using System;

class Program
{
    static void Main()
    {
        int n = InputModule.ReadInt("Введите число: ");
        int[] arr = InputModule.ReadArray("Введите массив (5 чисел): ", 5);

        if (ValidationModule.IsValidNumber(n, 1, 100) && ValidationModule.IsValidArray(arr))
            ProcessingModule.PrintResults(n, arr);
        else
            Console.WriteLine("Ошибка ввода данных");
    }
}