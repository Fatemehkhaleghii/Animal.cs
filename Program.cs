using System;

namespace animal
{
    class Program
    {
        static void Main(string[] args)
        {
            IAnimal horse = new Horse();
            IAnimal parrot = new Parrot();
            IAnimal cheetah = new Cheetah();
            IAnimal canary = new Canary();

            horse.MakeSound();
            horse.Eat();
            horse.Walk();
            horse.Sleep();

            Console.WriteLine();

            parrot.MakeSound();
            parrot.Eat();
            parrot.Walk();
            parrot.Sleep();

            Console.WriteLine();

            cheetah.MakeSound();
            cheetah.Eat();
            cheetah.Walk();
            cheetah.Sleep();

            Console.WriteLine();

            canary.MakeSound();
            canary.Eat();
            canary.Walk();
            canary.Sleep();

            Console.WriteLine("\nEnd of program");
            Console.ReadKey();
        }
    }
}