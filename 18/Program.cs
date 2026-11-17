using System;
using System.Collections.Generic;

namespace ConsoleApp3
{
    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("         ПРАКТИЧЕСКАЯ 18\n=================================\n выберите задание (1,24)\n================================= ");
                if (!int.TryParse(Console.ReadLine(), out int task) || task < 0 || task > 24)
                    continue;
                if (task == 0) return;

                Console.Clear();
                switch (task)
                {
                    case 1: Task1(); break;
                    case 2: Task2(); break;
                    case 3: Task3(); break;
                    case 4: Task4(); break;
                    case 5: Task5(); break;
                    case 6: Task6(); break;
                    case 7: Task7(); break;
                    case 8: Task8(); break;
                    case 9: Task9(); break;
                    case 10: Task10(); break;
                    case 11: Task11(); break;
                    case 12: Task12(); break;
                    case 13: Task13(); break;
                    case 14: Task14(); break;
                    case 15: Task15(); break;
                    case 16: Task16(); break;
                    case 17: Task17(); break;
                    case 18: Task18(); break;
                    case 19: Task19(); break;
                    case 20: Task20(); break;
                    case 21: Task21(); break;
                    case 22: Task22(); break;
                    case 23: Task23(); break;
                    case 24: Task24(); break;
                }
                Console.WriteLine("\nнажмите enter");
                Console.ReadKey();
            }
        }

        static double ReadDouble(string prompt)
        {
            Console.Write(prompt);
            return double.Parse(Console.ReadLine());
        }

        static int ReadInt(string prompt)
        {
            Console.Write(prompt);
            return int.Parse(Console.ReadLine());
        }

        static long ReadLong(string prompt)
        {
            Console.Write(prompt);
            return long.Parse(Console.ReadLine());
        }

        static ulong ReadUlong(string prompt)
        {
            Console.Write(prompt);
            return ulong.Parse(Console.ReadLine());
        }

        static void ReadInterval(out double a, out double b, out double h)
        {
            a = ReadDouble("a = ");
            b = ReadDouble("b = ");
            h = ReadDouble("h = ");
        }

        static double Integrate(double a, double b, double h, Func<double, double> f)
        {
            double area = 0;
            for (double x = a; x < b; x += h)
                area += f(x) * h;
            return area;
        }

        static void DrawGraph(double xMin, double xMax, double yMin, double yMax, Func<double, double> f)
        {
            const int width = 60;
            const int height = 20;
            char[,] screen = new char[height, width];
            for (int i = 0; i < height; i++)
                for (int j = 0; j < width; j++)
                    screen[i, j] = ' ';

            for (int col = 0; col < width; col++)
            {
                double x = xMin + (xMax - xMin) * col / (width - 1);
                double y = f(x);
                int row = (int)((yMax - y) / (yMax - yMin) * (height - 1));
                if (row >= 0 && row < height)
                    screen[row, col] = '*';
            }

            for (int i = 0; i < height; i++)
            {
                for (int j = 0; j < width; j++)
                    Console.Write(screen[i, j]);
                Console.WriteLine();
            }
        }

        static int DigitSum(int num, int digits)
        {
            int s = 0;
            for (int i = 0; i < digits; i++)
            {
                s += num % 10;
                num /= 10;
            }
            return s;
        }

        static int DigitSum(long n)
        {
            int s = 0;
            while (n > 0)
            {
                s += (int)(n % 10);
                n /= 10;
            }
            return s;
        }

        static void Task1()
        {
            ReadInterval(out double a, out double b, out double h);

            double maxY = double.MinValue;
            double maxX = a;
            for (double x = a; x <= b; x += h)
            {
                double y = 5 * Math.Cos(3 * x);
                if (y > maxY)
                {
                    maxY = y;
                    maxX = x;
                }
            }
            Console.WriteLine($"максимум y = {maxY:F6} при x = {maxX:F6}");
        }

        static void Task2()
        {
            int n = ReadInt("кол-во четных чисел: ");
            if (n % 2 != 0 || n <= 0)
            {
                Console.WriteLine("число нечетное");
                return;
            }
            int half = n / 2;
            long total = 0;
            int max = (int)Math.Pow(10, half);
            for (int i = 0; i < max; i++)
            {
                int sum1 = DigitSum(i, half);
                for (int j = 0; j < max; j++)
                {
                    if (DigitSum(j, half) == sum1)
                        total++;
                }
            }
            Console.WriteLine($"кол-во счастливых билетов: {total}");
        }

        static void Task3()
        {
            ReadInterval(out double a, out double b, out double h);
            Console.WriteLine($"площадь = {Integrate(a, b, h, x => 7 * Math.Sin(x)):F6}");
        }

        static void Task4()
        {
            ulong n = ReadUlong("Число: ");
            Console.WriteLine(Convert.ToString((long)n, 16).ToUpper());
        }

        static void Task5()
        {
            ReadInterval(out double a, out double b, out double h);
            Console.WriteLine($"площадь = {Integrate(a, b, h, x => 2 * x + 2 * Math.Sin(x / 3)):F6}");
        }

        static void Task6()
        {
            ulong n = ReadUlong("число: ");
            int zeros = 0;
            if (n == 0) zeros = 1;
            else
            {
                while (n > 0)
                {
                    if ((n & 1) == 0) zeros++;
                    n >>= 1;
                }
            }
            Console.WriteLine($"кол-во нулей: {zeros}");
        }

        static void Task7()
        {
            double r = ReadDouble("радиус: ");
            int n = ReadInt("итераций: ");

            int inside = 0;
            for (int i = 0; i < n; i++)
            {
                double x = (rnd.NextDouble() * 2 - 1) * r;
                double y = (rnd.NextDouble() * 2 - 1) * r;
                double z = (rnd.NextDouble() * 2 - 1) * r;
                if (x * x + y * y + z * z <= r * r)
                    inside++;
            }
            double volMc = (double)inside / n * Math.Pow(2 * r, 3);
            double volTrue = 4.0 / 3 * Math.PI * r * r * r;
            Console.WriteLine($"объём мк: {volMc:F6}");
            Console.WriteLine($"точный: {volTrue:F6}");
            Console.WriteLine($"погрешность: {Math.Abs(volMc - volTrue):F6}");
        }

        static void Task8()
        {
            double A = ReadDouble("A = ");
            double w = ReadDouble("w = ");
            DrawGraph(-2 * Math.PI / w, 2 * Math.PI / w, -A, A, x => A * Math.Sin(w * x));
        }

        static void Task9()
        {
            Console.Write("число (как восьмеричное): ");
            string s = Console.ReadLine();
            ulong result = 0;
            foreach (char c in s)
            {
                int d = c - '0';
                if (d < 0 || d > 7)
                {
                    Console.WriteLine("некорректная восьмеричная цифра");
                    return;
                }
                result = result * 8 + (ulong)d;
            }
            Console.WriteLine(result);
        }

        static void Task10()
        {
            int d = ReadInt("диаметр: ");
            double r = d / 2.0;
            int size = d + 2;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    double dx = x - r;
                    double dy = y - r;
                    if (Math.Abs(dx * dx + dy * dy - r * r) < r * 0.5)
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        static void Task11()
        {
            double a = ReadDouble("a = ");
            double b = ReadDouble("b = ");
            double c = ReadDouble("c = ");
            int n = ReadInt("Итераций: ");

            double disc = b * b - 4 * a * c;
            if (disc <= 0)
            {
                Console.WriteLine("нет пересечения с осью x");
                return;
            }
            double x1 = (-b - Math.Sqrt(disc)) / (2 * a);
            double x2 = (-b + Math.Sqrt(disc)) / (2 * a);
            if (x1 > x2) (x1, x2) = (x2, x1);

            double yMin = 0, yMax = 0;
            for (double x = x1; x <= x2; x += 0.01)
            {
                double y = a * x * x + b * x + c;
                if (y < yMin) yMin = y;
                if (y > yMax) yMax = y;
            }

            int inside = 0;
            for (int i = 0; i < n; i++)
            {
                double x = x1 + rnd.NextDouble() * (x2 - x1);
                double y = yMin + rnd.NextDouble() * (yMax - yMin);
                double fy = a * x * x + b * x + c;
                if ((y >= 0 && y <= fy) || (y <= 0 && y >= fy))
                    inside++;
            }
            double area = (double)inside / n * (x2 - x1) * (yMax - yMin);
            Console.WriteLine($"площадь = {Math.Abs(area):F6}");
        }

        static void Task12()
        {
            double eps = ReadDouble("точность: ");
            double pi = 0;
            int k = 0;
            double term;
            do
            {
                term = 4.0 / (2 * k + 1) * (k % 2 == 0 ? 1 : -1);
                pi += term;
                k++;
            } while (Math.Abs(term) > eps);
            Console.WriteLine($"членов: {k}");
            Console.WriteLine($"п = {pi:F10}");
        }

        static void Task13()
        {
            double A = ReadDouble("A = ");
            double tau = ReadDouble("tau = ");
            DrawGraph(0, 5 * tau, 0, A, x => A * Math.Exp(-x / tau));
        }

        static void Task14()
        {
            double A = ReadDouble("A = ");
            double w = ReadDouble("w = ");
            double alpha = ReadDouble("alpha = ");
            int n = ReadInt("итераций: ");

            double t1 = (Math.PI - alpha) / w;
            double t2 = (2 * Math.PI - alpha) / w;
            if (t1 > t2) (t1, t2) = (t2, t1);

            int inside = 0;
            for (int i = 0; i < n; i++)
            {
                double t = t1 + rnd.NextDouble() * (t2 - t1);
                double y = rnd.NextDouble() * A;
                double fy = A * Math.Sin(w * t + alpha);
                if (y <= fy && fy > 0)
                    inside++;
            }
            double area = (double)inside / n * (t2 - t1) * A;
            Console.WriteLine($"площадь = {area:F6}");
        }

        static void Task15()
        {
            double r = ReadDouble("радиус: ");
            double eps = ReadDouble("точность: ");

            int n = 1000;
            double prev = 0;
            double area;
            do
            {
                int inside = 0;
                for (int i = 0; i < n; i++)
                {
                    double x = (rnd.NextDouble() * 2 - 1) * r;
                    double y = (rnd.NextDouble() * 2 - 1) * r;
                    if (x * x + y * y <= r * r)
                        inside++;
                }
                area = (double)inside / n * 4 * r * r;
                if (Math.Abs(area - prev) < eps) break;
                prev = area;
                n *= 2;
            } while (n < 10000000);
            Console.WriteLine($"площадь ≈ {area:F6}");
            Console.WriteLine($"итераций: {n}");
        }

        static void Task16()
        {
            ReadInterval(out double a, out double b, out double h);
            Console.WriteLine($"площадь = {Integrate(a, b, h, x => 3 * x * x - 2 * x + 5):F6}");
        }

        static void Task17()
        {
            int d = ReadInt("меньшая диагональ: ");
            int big = d * 2;
            int midY = d;
            int midX = big / 2;

            for (int y = 0; y <= d * 2; y++)
            {
                for (int x = 0; x <= big; x++)
                {
                    int dx = Math.Abs(x - midX);
                    int dy = Math.Abs(y - midY);
                    if (dx * d + dy * (big / 2) == d * (big / 2))
                        Console.Write("*");
                    else
                        Console.Write(" ");
                }
                Console.WriteLine();
            }
        }

        static void Task18()
        {
            double A = ReadDouble("A = ");
            double C = ReadDouble("C = ");
            double yMin = Math.Min(C, A * 25 + C) - 1;
            double yMax = Math.Max(C, A * 25 + C) + 1;
            DrawGraph(-5, 5, yMin, yMax, x => A * x * x + C);
        }

        static void Task19()
        {
            int digits = ReadInt("кол-во цифр: ");
            int sum = ReadInt("сумма цифр: ");

            long start = (long)Math.Pow(10, digits - 1);
            long end = (long)Math.Pow(10, digits) - 1;
            if (digits == 1) start = 0;

            for (long i = start; i <= end; i++)
            {
                if (DigitSum(i) == sum)
                    Console.Write(i + " ");
            }
            Console.WriteLine();
        }

        static void Task20()
        {
            double a = ReadDouble("a = ");
            double b = ReadDouble("b = ");
            double c = ReadDouble("c = ");
            double d = ReadDouble("d = ");
            double eps = ReadDouble("точность: ");
            double x = ReadDouble("начальное приближение: ");

            double f, df;
            do
            {
                f = a * x * x * x + b * x * x + c * x + d;
                df = 3 * a * x * x + 2 * b * x + c;
                if (Math.Abs(df) < 1e-12) break;
                x = x - f / df;
            } while (Math.Abs(f) > eps);
            Console.WriteLine($"корень = {x:F10}");
        }

        static void Task21()
        {
            ulong n = ReadUlong("число: ");
            int ones = 0;
            while (n > 0)
            {
                ones += (int)(n & 1);
                n >>= 1;
            }
            Console.WriteLine(ones % 2 == 0 ? "четное" : "нечетное");
        }

        static void Task22()
        {
            long n = ReadLong("число: ");
            for (long i = 1; i <= n; i++)
                if (n % i == 0)
                    Console.Write(i + " ");
            Console.WriteLine();
        }

        static void Task23()
        {
            int k = ReadInt("кол-во единиц: ");
            if (k < 0 || k > 64)
            {
                Console.WriteLine("некорректно");
                return;
            }
            List<ulong> result = new List<ulong>();
            Generate(0, 0, k, 0, result);
            foreach (var v in result)
                Console.Write(v + " ");
            Console.WriteLine();
        }

        static void Generate(int pos, int used, int k, ulong current, List<ulong> result)
        {
            if (used == k)
            {
                result.Add(current);
                return;
            }
            if (pos == 64) return;
            Generate(pos + 1, used, k, current, result);
            Generate(pos + 1, used + 1, k, current | (1UL << pos), result);
        }

        static void Task24()
        {
            long x = ReadLong("X = ");
            long y = ReadLong("Y = ");
            long res = 0;
            long a = Math.Abs(x);
            long b = Math.Abs(y);
            while (b > 0)
            {
                if ((b & 1) == 1)
                    res += a;
                a <<= 1;
                b >>= 1;
            }
            if ((x < 0) ^ (y < 0))
                res = -res;
            Console.WriteLine(res);
        }
    }
}