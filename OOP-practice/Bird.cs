using System;

namespace OOPPractice
{
    public class Bird : Animal, IMovable
    {
        public bool CanFly { get; set; }

        public Bird(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
            Species = "Птах";
            CanFly = true;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            DisplayBreed();
            Console.WriteLine($"Вид: {Species}, Може літати: {(CanFly ? "Так" : "Ні")}");
        }

        public void MakeSound()
        {
            Console.WriteLine($"{Name} співає: Чирик-чирик!");
        }

        public void Move()
        {
            if (CanFly)
            {
                Console.WriteLine($"{Name} літає в небі");
            }
            else
            {
                Console.WriteLine($"{Name} стрибає по землі");
            }
        }
    }
}

