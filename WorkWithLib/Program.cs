using System;
using System.Collections.Generic;
using ListLib;

namespace WorkWithLib
{
    class StringLengthComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            if (x == null && y == null) return 0;
            if (x == null) return -1;
            if (y == null) return 1;
            return x.Length.CompareTo(y.Length);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            var numbers = new ListLib<int>(new[] { 42, 7, 19, 3, 25, 7 });
            Console.WriteLine("Исходный список чисел: " + string.Join(", ", numbers));

            numbers.Sort(Comparer<int>.Default);
            Console.WriteLine("После сортировки по возрастанию: " + string.Join(", ", numbers));

            var words = new ListLib<string>(new[] { "apple", "hi", "banana", "a", "cat" });
            Console.WriteLine("\nИсходный список строк: " + string.Join(", ", words));

            words.Sort(new StringLengthComparer());
            Console.WriteLine("После сортировки по длине: " + string.Join(", ", words));
        }
    }
}
