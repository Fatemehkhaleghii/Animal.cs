using System;

namespace animal
{
    class Parrot : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("The parrot hops on the branch.");
        }

        public void Eat()
        {
            Console.WriteLine("The parrot eats seeds and fruits.");
        }

        public void Sleep()
        {
            Console.WriteLine("The parrot sleeps inside the cage.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Parrot says: Hello! Squawk!");
        }
    }
}