using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp4
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("ВЫБРАТЬ ПОДГРУППУ 1,2:\n======================");
                if (!int.TryParse(Console.ReadLine(), out int group) || group < 0 || group > 2)
                    continue;
                if (group == 0) return;

                Console.WriteLine("======================\nНОМЕР ЗАДАНИЯ 1,14:\n======================");
                if (!int.TryParse(Console.ReadLine(), out int num) || num < 1 || num > 14)
                    continue;

                Console.Clear();
                if (group == 1)
                {
                    switch (num)
                    {
                        case 1: Group1Task1(); break;
                        case 2: Group1Task2(); break;
                        case 3: Group1Task3(); break;
                        case 4: Group1Task4(); break;
                        case 5: Group1Task5(); break;
                        case 6: Group1Task6(); break;
                        case 7: Group1Task7(); break;
                        case 8: Group1Task8(); break;
                        case 9: Group1Task9(); break;
                        case 10: Group1Task10(); break;
                        case 11: Group1Task11(); break;
                        case 12: Group1Task12(); break;
                        case 13: Group1Task13(); break;
                        case 14: Group1Task14(); break;
                    }
                }
                else
                {
                    switch (num)
                    {
                        case 1: Group2Task1(); break;
                        case 2: Group2Task2(); break;
                        case 3: Group2Task3(); break;
                        case 4: Group2Task4(); break;
                        case 5: Group2Task5(); break;
                        case 6: Group2Task6(); break;
                        case 7: Group2Task7(); break;
                        case 8: Group2Task8(); break;
                        case 9: Group2Task9(); break;
                        case 10: Group2Task10(); break;
                        case 11: Group2Task11(); break;
                        case 12: Group2Task12(); break;
                        case 13: Group2Task13(); break;
                        case 14: Group2Task14(); break;
                    }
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

        static string[] ReadParts(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine().Split();
        }

        static double[] ReadNums(string prompt)
        {
            return ReadParts(prompt).Select(double.Parse).ToArray();
        }

        static List<(double x, double y)> ReadPoints(int n)
        {
            var pts = new List<(double x, double y)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("x y: ");
                pts.Add((p[0], p[1]));
            }
            return pts;
        }

        static List<(double x, double y, double z)> ReadPoints3D(int n)
        {
            var pts = new List<(double x, double y, double z)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("x y z: ");
                pts.Add((p[0], p[1], p[2]));
            }
            return pts;
        }

        static double Dist(double x1, double y1, double x2, double y2)
        {
            double dx = x1 - x2, dy = y1 - y2;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        static double Dist3(double x1, double y1, double z1, double x2, double y2, double z2)
        {
            double dx = x1 - x2, dy = y1 - y2, dz = z1 - z2;
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        static double Heron(double a, double b, double c)
        {
            double p = (a + b + c) / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }

        static void Group1Task1()
        {
            double a = ReadDouble("a = ");
            double b = ReadDouble("b = ");
            double c = ReadDouble("c = ");
            double d = b * b - 4 * a * c;
            if (d < 0) Console.WriteLine("действительных корней нет");
            else if (d == 0) Console.WriteLine($"x = {-b / (2 * a)}");
            else
            {
                Console.WriteLine($"x1 = {(-b + Math.Sqrt(d)) / (2 * a)}");
                Console.WriteLine($"x2 = {(-b - Math.Sqrt(d)) / (2 * a)}");
            }
        }

        static void Group1Task2()
        {
            double a = ReadDouble("a = ");
            double b = ReadDouble("b = ");
            double c = ReadDouble("c = ");
            Console.WriteLine($"S = {Heron(a, b, c)}");
        }

        static void Group1Task3()
        {
            int nmin = ReadInt("n_min = ");
            int nmax = ReadInt("n_max = ");
            long p1 = 1, p2 = 1, p3 = 1;
            for (int i = nmin; i <= nmax; i++) if (i % 2 != 0) p1 *= i;
            int j = nmin; while (j <= nmax) { if (j % 2 != 0) p2 *= j; j++; }
            int k = nmin; do { if (k % 2 != 0) p3 *= k; k++; } while (k <= nmax);
            Console.WriteLine($"for: {p1}\nwhile: {p2}\ndo-while: {p3}");
        }

        static void Group1Task4()
        {
            int nmin = ReadInt("n_min = ");
            int nmax = ReadInt("n_max = ");
            long p = 1;
            for (int i = nmin; i <= nmax; i++) if (i % 2 == 0 && i % 4 == 0) p *= i;
            Console.WriteLine(p);
        }

        static void Group1Task5()
        {
            int N = ReadInt("N = ");
            long sumCycle = 0; long term = 1;
            for (int i = 0; i <= N; i++) { sumCycle += term; term *= 2; }
            long sumFormula = (long)Math.Pow(2, N + 1) - 1;
            Console.WriteLine($"цикл: {sumCycle}\nформула: {sumFormula}");
        }

        static void Group1Task6()
        {
            int N = ReadInt("N = ");
            double sumCycle = 0; double term = 1;
            for (int i = 0; i <= N; i++) { sumCycle += term; term /= 2; }
            double sumFormula = 2 - Math.Pow(0.5, N);
            Console.WriteLine($"цикл: {sumCycle}\nфрмула: {sumFormula}");
        }

        static double CosSeries(double x)
        {
            x = x - 2 * Math.PI * Math.Truncate(x / (2 * Math.PI));
            double s = 0, r = 1; int n = 0;
            while (Math.Abs(r) > 1e-15) { s += r; n += 2; r = -r * x * x / (n * (n - 1)); }
            return s;
        }

        static void Group1Task7()
        {
            double x = ReadDouble("x (радианы) = ");
            Console.WriteLine($"ряд: {CosSeries(x)}\nMath.Cos: {Math.Cos(x)}");
        }

        static double TanSeries(double x)
        {
            return CosSeries(x) == 0 ? double.NaN : Math.Sin(x) / CosSeries(x);
        }

        static void Group1Task8()
        {
            double x = ReadDouble("x (радианы) = ");
            Console.WriteLine($"ряд: {TanSeries(x)}\nMath.Tan: {Math.Tan(x)}");
        }

        static int Gcd(int a, int b) { while (b != 0) { int t = b; b = a % b; a = t; } return a; }

        static void Group1Task9()
        {
            for (int a = 1; a <= 100; a++)
            {
                int y1 = a * a * (a * a + 12) - 5;
                int y2 = a * (a * a + 1);
                if (Gcd(Math.Abs(y1), Math.Abs(y2)) > 1) Console.Write(a + " ");
            }
            Console.WriteLine();
        }

        static long BinomCoeff(int n, int k)
        {
            long t = 1;
            for (int i = 1; i <= k; i++) t = t * (n - k + i) / i;
            return t;
        }

        static void Group1Task10()
        {
            int n = ReadInt("n = ");
            int aa = ReadInt("a = ");
            Console.Write($"(x+{aa})^{n} = ");
            for (int k = 0; k <= n; k++)
            {
                long c = BinomCoeff(n, k) * (long)Math.Pow(aa, n - k);
                if (k > 0) Console.Write(" + ");
                if (c != 1 || k == n) Console.Write(c);
                if (k > 0) Console.Write(k == 1 ? "x" : $"x^{k}");
            }
            Console.WriteLine();
        }

        static void Group1Task11()
        {
            Console.WriteLine("1 - USD->RUB\n2 - RUB->USD\n3 - EUR->RUB\n4 - RUB->EUR");
            int ch = int.Parse(Console.ReadLine());
            double s = ReadDouble("Ссмма: ");
            switch (ch)
            {
                case 1: Console.WriteLine(s * 90); break;
                case 2: Console.WriteLine(s / 90); break;
                case 3: Console.WriteLine(s * 100); break;
                case 4: Console.WriteLine(s / 100); break;
                default: Console.WriteLine("ошибка"); break;
            }
        }

        static void Group1Task12()
        {
            int n = ReadInt("число: ");
            Console.WriteLine($"2: {Convert.ToString(n, 2)}");
            Console.WriteLine($"8: {Convert.ToString(n, 8)}");
            Console.WriteLine($"16: {Convert.ToString(n, 16).ToUpper()}");
        }

        static void Group1Task13()
        {
            Console.Write("hex: ");
            Console.WriteLine(Convert.ToInt32(Console.ReadLine(), 16));
        }

        static void Group1Task14()
        {
            double phi = (1 + Math.Sqrt(5)) / 2;
            long f1 = 1, f2 = 1; int n = 2;
            while (true)
            {
                long f = f1 + f2; f1 = f2; f2 = f; n++;
                if (Math.Abs((double)f2 / f1 - phi) < 1e-10) { Console.WriteLine(n); break; }
            }
        }

        static void Group2Task1()
        {
            int n = ReadInt("кол-во точек: ");
            var pts = new List<(double x, double y, double z, double d)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums($"x y z точки {i + 1}: ");
                pts.Add((p[0], p[1], p[2], Dist3(p[0], p[1], p[2], 0, 0, 0)));
            }
            pts = pts.OrderBy(p => p.d).ToList();
            foreach (var p in pts) Console.WriteLine($"{p.x} {p.y} {p.z} dist={p.d}");
            double maxd = 0, mind = double.MaxValue;
            for (int i = 0; i < n; i++)
                for (int j = i + 1; j < n; j++)
                {
                    double dd = Dist3(pts[i].x, pts[i].y, pts[i].z, pts[j].x, pts[j].y, pts[j].z);
                    if (dd > maxd) maxd = dd;
                    if (dd < mind) mind = dd;
                }
            Console.WriteLine($"max dist: {maxd}\nmin dist: {mind}");
        }

        static void Group2Task2()
        {
            int n = ReadInt("кол-во вершин: ");
            var pts = ReadPoints(n);
            double peri = 0, area = 0;
            for (int i = 0; i < n; i++)
            {
                var a = pts[i];
                var b = pts[(i + 1) % n];
                peri += Dist(a.x, a.y, b.x, b.y);
                area += a.x * b.y - b.x * a.y;
            }
            Console.WriteLine($"периметр: {peri}\nплощадь: {Math.Abs(area) / 2}");
        }

        static void Group2Task3()
        {
            int n = ReadInt("кол-во точек: ");
            var pts = ReadPoints(n).Select((p, i) => (p.x, p.y, id: i + 1)).ToList();
            foreach (var p in pts.OrderBy(p => Math.Atan2(p.y, p.x)))
                Console.WriteLine($"№{p.id}: {p.x} {p.y}");
        }

        static void Group2Task4()
        {
            int n = ReadInt("кол-во точек (четное): ");
            var pts = ReadPoints(n).Select((p, i) => (p.x, p.y, id: i + 1)).ToList();
            for (int i = 0; i < n; i += 2)
                Console.WriteLine($"пара: №{pts[i].id} и №{pts[i + 1].id}");
        }

        static void Group2Task5()
        {
            int n = ReadInt("кол-во: ");
            var nums = new List<(double re, double im, double mod)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("re im: ");
                nums.Add((p[0], p[1], Math.Sqrt(p[0] * p[0] + p[1] * p[1])));
            }
            foreach (var c in nums.OrderBy(c => c.mod)) Console.WriteLine($"{c.re}+{c.im}i mod={c.mod}");
            int q = ReadInt("квадрант (1-4): ");
            foreach (var c in nums)
            {
                bool ok = (q == 1 && c.re > 0 && c.im > 0) || (q == 2 && c.re < 0 && c.im > 0) ||
                          (q == 3 && c.re < 0 && c.im < 0) || (q == 4 && c.re > 0 && c.im < 0);
                if (ok) Console.WriteLine($"{c.re}+{c.im}i");
            }
            double pre = 1, pim = 0;
            foreach (var c in nums) { double nr = pre * c.re - pim * c.im; pim = pre * c.im + pim * c.re; pre = nr; }
            Console.WriteLine($"произведение: {pre}+{pim}i");
        }

        static void Group2Task6()
        {
            int n = ReadInt("кол-во точек: ");
            var pts = ReadPoints(n);
            double cx = pts.Average(p => p.x);
            double cy = pts.Average(p => p.y);
            foreach (var p in pts.OrderBy(p => Dist(p.x, p.y, cx, cy)))
                Console.WriteLine($"{p.x} {p.y}");
            Console.WriteLine($"Возможно правильный {n}-угольник");
        }

        static void Group2Task7()
        {
            int n = ReadInt("кол-во: ");
            var rects = new List<(double a, double b, double s)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("a b: ");
                rects.Add((p[0], p[1], p[0] * p[1]));
            }
            foreach (var r in rects.OrderBy(r => r.s))
                Console.WriteLine($"{r.a}x{r.b} S={r.s} {(r.a > r.b ? "горизонтальный" : "вертикальный")}");
        }

        static void Group2Task8()
        {
            int n = ReadInt("кол-во точек: ");
            var pts = new List<(double x, double y, string color)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadParts("x y color: ");
                pts.Add((double.Parse(p[0]), double.Parse(p[1]), p[2]));
            }
            var groups = pts.GroupBy(p => p.color);
            foreach (var g in groups.OrderBy(g => g.Key))
            {
                double len = 0;
                var list = g.ToList();
                for (int i = 1; i < list.Count; i++)
                    len += Dist(list[i].x, list[i].y, list[i - 1].x, list[i - 1].y);
                Console.WriteLine($"цвет {g.Key}: длина {len}");
            }
        }

        static void Group2Task9()
        {
            int n = ReadInt("кол-во точек: ");
            var ordered = ReadPoints(n).Select((p, i) => (p.x, p.y, id: i + 1))
                                       .OrderBy(p => Math.Atan2(p.y, p.x)).ToList();
            foreach (var p in ordered) Console.WriteLine($"№{p.id}");
            double mind = double.MaxValue; int a = 0, b = 0;
            for (int i = 0; i < n; i++)
            {
                var p1 = ordered[i];
                var p2 = ordered[(i + 1) % n];
                double d = Dist(p1.x, p1.y, p2.x, p2.y);
                if (d < mind) { mind = d; a = p1.id; b = p2.id; }
            }
            Console.WriteLine($"кратчайший сегмент: {a}-{b}");
        }

        static void Group2Task10()
        {
            int n = ReadInt("кол-во прямоугольников: ");
            double minx = double.MaxValue, miny = double.MaxValue, maxx = double.MinValue, maxy = double.MinValue;
            var rects = new List<(double x1, double y1, double x2, double y2)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("x1 y1 x2 y2: ");
                rects.Add((p[0], p[1], p[2], p[3]));
                minx = Math.Min(minx, Math.Min(p[0], p[2]));
                miny = Math.Min(miny, Math.Min(p[1], p[3]));
                maxx = Math.Max(maxx, Math.Max(p[0], p[2]));
                maxy = Math.Max(maxy, Math.Max(p[1], p[3]));
            }
            Console.WriteLine($"охватывающий: ({minx},{miny})-({maxx},{maxy})");
            var pt = ReadNums("точка x y: ");
            for (int i = 0; i < n; i++)
                if (pt[0] >= Math.Min(rects[i].x1, rects[i].x2) && pt[0] <= Math.Max(rects[i].x1, rects[i].x2) &&
                    pt[1] >= Math.Min(rects[i].y1, rects[i].y2) && pt[1] <= Math.Max(rects[i].y1, rects[i].y2))
                    Console.WriteLine($"прямоугольник {i + 1}");
        }

        static void Group2Task11()
        {
            var stars = new List<(string name, double mag, double dist, double ra, double dec)>();
            int n = ReadInt("кол-во звезд: ");
            for (int i = 0; i < n; i++)
            {
                var p = ReadParts("название величина расстояние ra dec: ");
                stars.Add((p[0], double.Parse(p[1]), double.Parse(p[2]), double.Parse(p[3]), double.Parse(p[4])));
            }
            foreach (var s in stars.OrderBy(s => s.dist)) Console.WriteLine($"{s.name} dist={s.dist}");
            double m = ReadDouble("поиск по величине: ");
            foreach (var s in stars.Where(s => s.mag == m)) Console.WriteLine(s.name);
        }

        static void Group2Task12()
        {
            int n = ReadInt("кол-во: ");
            var tris = new List<(double a, double b, double c, double s)>();
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("a b c: ");
                Array.Sort(p);
                tris.Add((p[0], p[1], p[2], Heron(p[0], p[1], p[2])));
            }
            foreach (var t in tris.OrderBy(t => t.s)) Console.WriteLine($"{t.a} {t.b} {t.c} S={t.s}");
        }

        static void Group2Task13()
        {
            int n = ReadInt("кол-во: ");
            var polys = new List<(double s, int v, double peri)>();
            double sumS = 0, sumP = 0;
            for (int i = 0; i < n; i++)
            {
                var p = ReadNums("площадь вершины: ");
                double side = Math.Sqrt(4 * p[0] / p[1] * Math.Tan(Math.PI / p[1]));
                double peri = side * p[1];
                polys.Add((p[0], (int)p[1], peri));
                sumS += p[0]; sumP += peri;
            }
            foreach (var p in polys.OrderBy(p => p.s).ThenBy(p => p.peri)) Console.WriteLine($"S={p.s} V={p.v} P={p.peri}");
            Console.WriteLine($"сумма S={sumS} сумма P={sumP}");
        }

        static void Group2Task14()
        {
            int n = ReadInt("кол-во точек: ");
            var pts = ReadPoints3D(n);
            Console.Write("приоритет yxz: ");
            string order = Console.ReadLine().ToUpper();
            pts = pts.OrderBy(p => order[0] == 'X' ? p.x : order[0] == 'Y' ? p.y : p.z)
                     .ThenBy(p => order[1] == 'X' ? p.x : order[1] == 'Y' ? p.y : p.z)
                     .ThenBy(p => order[2] == 'X' ? p.x : order[2] == 'Y' ? p.y : p.z).ToList();
            foreach (var p in pts) Console.WriteLine($"{p.x} {p.y} {p.z}");
        }
    }
}