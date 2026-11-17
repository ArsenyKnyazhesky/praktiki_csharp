using System;

namespace ConsoleApp6
{
    class AverageMethods
    {
        public double Average(int[] numbers)
        {
            int sum = 0;

            foreach (int i in numbers)
            {
                sum += i;
            }

            return (float)sum / numbers.Length;
        }

        public float Average(float[] numbers)
        {
            float sum = 0;

            foreach (float f in numbers)
            {
                sum += f;
            }

            return sum / numbers.Length;
        }
    }

    class Circle
    {
        private int x;
        private int y;
        private int radius;

        public Circle()
        {
            x = 0;
            y = 0;
            radius = 0;
        }

        public Circle(int radius)
        {
            x = 0;
            y = 0;
            this.radius = radius;
        }

        public Circle(int x, int y)
        {
            this.x = x;
            this.y = y;
            radius = 0;
        }

        public Circle(int x, int y, int radius)
        {
            this.x = x;
            this.y = y;
            this.radius = radius;
        }

        public void Show()
        {
            Console.WriteLine($"X = {x}, Y = {y}, радиус = {radius}");
        }
    }

    class Program
    {
        static void Main()
        {
            AverageMethods avg = new AverageMethods();

            Console.WriteLine("Задание 1");

            Console.WriteLine("Среднее для int: " + avg.Average(new int[] { 10, 20, 30, 40, 50 }));
            Console.WriteLine("Среднее для float: " + avg.Average(new float[] { 1.5f, 2.5f, 3.5f, 4.5f }));

            Console.WriteLine("Задание 2");

            Circle circle1 = new Circle();
            Circle circle2 = new Circle(10);
            Circle circle3 = new Circle(5, 7);
            Circle circle4 = new Circle(5, 7, 15);

            circle1.Show();
            circle2.Show();
            circle3.Show();
            circle4.Show();
        }
    }
}