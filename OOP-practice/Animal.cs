using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPractice
{
    public class Animal
    {
        public string Name { get; set; }

        private int age;
        protected string Breed { get; set; }
        internal string Species { get; set; }

        public Animal(string name, int age)
        {
            Name = name;
            this.age = age;
        }

        public int GetAge()
        {
            return age;
        }

        protected virtual void DisplayBreed()
        {
            Console.WriteLine($"Порода: {Breed}");
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Ім'я: {Name}, Вік: {GetAge()} років");
        }

        private void InternalMethod()
        {
            Console.WriteLine("Це приватний метод базового класу");
        }
    }
}


