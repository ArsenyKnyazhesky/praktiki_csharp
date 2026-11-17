using System;

namespace ConsoleApp8
{
    class Program
    {
        static void Main(string[] args)
        {
            DateTime date1 = new DateTime();
            Console.WriteLine(date1);
            Console.WriteLine(DateTime.MinValue);

            date1 = new DateTime(2015, 7, 20);
            Console.WriteLine(date1);

            date1 = new DateTime(2015, 7, 20, 18, 30, 25);
            Console.WriteLine(date1);

            Console.WriteLine(DateTime.Now);
            Console.WriteLine(DateTime.UtcNow);
            Console.WriteLine(DateTime.Today);

            DateTime someDate = new DateTime(1582, 10, 5);
            Console.WriteLine(someDate.DayOfWeek);

            date1 = new DateTime(2015, 7, 20, 18, 30, 25);
            Console.WriteLine(date1.AddHours(3));

            DateTime date2 = new DateTime(2015, 7, 20, 15, 30, 25);
            Console.WriteLine(date1.Subtract(date2));

            Console.WriteLine(date1.AddHours(-3));

            Console.WriteLine(date1.ToLocalTime());
            Console.WriteLine(date1.ToUniversalTime());
            Console.WriteLine(date1.ToLongDateString());
            Console.WriteLine(date1.ToShortDateString());
            Console.WriteLine(date1.ToLongTimeString());
            Console.WriteLine(date1.ToShortTimeString());

            DateTime now = DateTime.Now;

            Console.WriteLine("D: " + now.ToString("D"));
            Console.WriteLine("d: " + now.ToString("d"));
            Console.WriteLine("F: " + now.ToString("F"));
            Console.WriteLine("f: {0:f}", now);
            Console.WriteLine("G: {0:G}", now);
            Console.WriteLine("g: {0:g}", now);
            Console.WriteLine("M: {0:M}", now);
            Console.WriteLine("O: {0:O}", now);
            Console.WriteLine("o: {0:o}", now);
            Console.WriteLine("R: {0:R}", now);
            Console.WriteLine("s: {0:s}", now);
            Console.WriteLine("T: {0:T}", now);
            Console.WriteLine("t: {0:t}", now);
            Console.WriteLine("u: {0:U}", now);
            Console.WriteLine("v: {0:v}", now);
            Console.WriteLine("Y: {0:Y}", now);

            Console.WriteLine(now.ToString("hh:mm:ss"));
            Console.WriteLine(now.ToString("dd.MM.yyyy"));

            Console.ReadKey();
        }
    }
}