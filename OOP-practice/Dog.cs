using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPPractice
{
    public class Dog : Animal, IMovable
    {
        public string BreedType { get; set; }

        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
            Species = "Собака";
            BreedType = breed;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            DisplayBreed();
            Console.WriteLine($"Вид: {Species}");
        }

        public void MakeSound()
        {
            Console.WriteLine($"{Name} гавкає: Гав-гав!");
        }

        public void Move()
        {
            Console.WriteLine($"{Name} біжить на чотирьох лапах");
        }

        public void ShowProtectedInfo()
        {
            Console.WriteLine($"Захищена властивість доступна: {Breed}");
            DisplayBreed();
        }
    }
}

