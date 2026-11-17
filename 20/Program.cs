using System;

namespace ConsoleApp5
{
    class Program
        {
        static int Summa()
        {
            int i;
            if (!int.TryParse(Console.ReadLine(), out i)) return 0;
            
            return i + Summa();
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Summa());
        }
    }
}