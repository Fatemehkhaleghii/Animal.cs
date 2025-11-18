using System;

namespace animal
{
    class Cheetah : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("The cheetah moves quickly and smoothly.");
        }

        public void Eat()
        {
            Console.WriteLine("The cheetah eats fresh meat.");
        }

        public void Sleep()
        {
            Console.WriteLine("The cheetah rests under the shade.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Cheetah makes sharp chirping sounds.");
        }
    }
}