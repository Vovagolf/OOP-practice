using System;

namespace OOPPractice
{
    public class Cat : Animal, IMovable
    {
        public string FurColor { get; set; }

        public Cat(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
            Species = "Кіт";
            FurColor = "Білий";
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            DisplayBreed();
            Console.WriteLine($"Вид: {Species}, Колір шерсті: {FurColor}");
        }

        public void MakeSound()
        {
            Console.WriteLine($"{Name} муркоче: Мяу-мяу!");
        }

        public void Move()
        {
            Console.WriteLine($"{Name} граціозно ступає на лапках");
        }
    }
}

