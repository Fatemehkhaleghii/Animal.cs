using System;

namespace animal
{
    class Horse : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("The horse is running strongly.");
        }

        public void Eat()
        {
            Console.WriteLine("The horse is eating hay.");
        }

        public void Sleep()
        {
            Console.WriteLine("The horse is sleeping while standing.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Horse says: Neigh!");
        }
    }
}