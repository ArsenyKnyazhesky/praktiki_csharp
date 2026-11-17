using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;
using System.IO;
using System.Xml.Linq;

namespace ConsoleApp1
{
    [Serializable]
    public class Person
    {
        public string Name { get; set; }

        public int[] Marks { get; set; } = new int[5];

        public Person() { }

        public Person(string name, params int[] marks)
        {
            Name = name;
            Marks = marks;
        }
    }

    class Program
    {
        private static void PrintPersonDetails(Person person, string title)
        {
            Console.Write($"{title}");
            Console.WriteLine($"{person.Name}");
            Console.WriteLine($"Оценки: {string.Join(" ", person.Marks)}");
        }

        private static void ShowBestStudent(Person[] list)
        {
            var best = list.OrderByDescending(p => ((float)p.Marks.Sum() / (float)p.Marks.Length)).FirstOrDefault();
            if (best != null)
            {
                PrintPersonDetails(best, "Лучший ученик - ");
            }
        }

        private static void ShowWorstStudent(Person[] list)
        {
            var worst = list.OrderBy(p => ((float)p.Marks.Sum() / (float)p.Marks.Length)).FirstOrDefault();
            if (worst != null)
            {
                PrintPersonDetails(worst, "Худший ученик - ");
            }
        }

        private static void ShowAllStudents(Person[] list)
        {
            Console.WriteLine("Cписок учеников:");
            foreach (var item in list)
            {
                Console.WriteLine($"Имя: {item.Name}, Оценки: {string.Join(", ", item.Marks)}");
            }
        }

        private static void FilterByAverage(Person[] list)
        {
            Console.Write("Введите средний балл ");
            if (float.TryParse(Console.ReadLine(), out float threshold))
            {
                Console.WriteLine($"Средний балл {(int)threshold}");
                var filtered = list.Where(p => ((float)p.Marks.Sum() / (float)p.Marks.Length) > threshold)
                                   .OrderByDescending(p => ((float)p.Marks.Sum() / (float)p.Marks.Length))
                                   .ToList();

                ShowAllStudents(filtered.ToArray());
            }
        }

        static void Main(string[] args)
        {
            if (!File.Exists("people.xml"))
            {
                Console.WriteLine("Файл people.xml не найден.");
                return;
            }

            Person[] people = new Person[5];
            XmlSerializer serializer = new XmlSerializer(typeof(Person[]));
            using (StreamReader reader = new StreamReader("people.xml"))
            {
                people = (Person[])serializer.Deserialize(reader);
            }

            while (true)
            {
                Console.WriteLine("Команды:");
                Console.WriteLine("0 - Выход;");
                Console.WriteLine("1 - Показать самого лучшего ученика;");
                Console.WriteLine("2 - Показать самого худшего ученика;");
                Console.WriteLine("3 - Показать весь список;");
                Console.WriteLine("4 - Показать учеников со средним баллом больше ...");

                Console.Write("Введите команду ");
                string? komand = Console.ReadLine();
                char kom;
                if (komand != null && komand.Length > 0)
                {
                    kom = komand[0];
                }
                else
                {
                    Console.Clear();
                    continue;
                }

                switch (kom)
                {
                    case '1':
                        ShowBestStudent(people);
                        break;
                    case '2':
                        ShowWorstStudent(people);
                        break;
                    case '3':
                        ShowAllStudents(people);
                        break;
                    case '4':
                        FilterByAverage(people);
                        break;
                    case '0':
                        return;
                }
            }
        }
    }
}