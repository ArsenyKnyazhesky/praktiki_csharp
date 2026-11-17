using System;
using System.IO;
using System.Linq;
using System.Text;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            string numbers = string.Join(",", Enumerable.Range(1, 500));
            File.WriteAllText("numbers.txt", numbers);

            string[] colors = {  "red", "green", "black", "white", "blue"};
            File.WriteAllLines("colors.txt", colors);

            string[] lines = File.ReadAllLines("colors.txt");
            string theLongestLine = lines.OrderByDescending(line => line.Length).First();
            int theLength = theLongestLine.Length;

            Console.WriteLine($"Самая длинная строка: '{theLongestLine}'");
            Console.WriteLine($"И ее длинна: {theLength}");
        }
    }
}