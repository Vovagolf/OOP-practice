using System;
using System.Collections.Generic;
using System.Text;

namespace OOPPractice
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var animals = new List<Animal>
            {
                new Dog("Оскар", 5, "Овчарка"),
                new Cat("Мурчик", 3, "Сіамська"),
                new Bird("Качка", 1, "Індокачка") { CanFly = true }
            };

            Console.WriteLine("=== Animals(тварини) ===");
            Console.OutputEncoding = Encoding.UTF8;
            foreach (var a in animals)
            {
                a.DisplayInfo();
                Console.WriteLine();
            }

            Console.WriteLine("=== IMovable actions ===");
            var movables = new List<IMovable>
            {
                new Dog("Бобік", 4, "Лабрадор"),
                new Cat("Пузатка", 2, "Британська"),
                new Bird("Горобчик", 1, "Горобець") // default is true
            };

            foreach (var m in movables)
            {
                m.MakeSound();
                m.Move();
                Console.WriteLine();
            }

            Console.WriteLine("=== Protected info ===");
            var demoDog = new Dog("Рекс", 6, "Німецька вівчарка");
            demoDog.ShowProtectedInfo();

            Console.WriteLine("Натисніть будь-яку клавішу для виходу...");
            Console.ReadKey();
        }
    }
}

