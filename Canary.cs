using System;

namespace animal
{
    class Canary : IAnimal
    {
        public void Walk()
        {
            Console.WriteLine("The canary hops lightly on the branch.");
        }

        public void Eat()
        {
            Console.WriteLine("The canary eats small seeds.");
        }

        public void Sleep()
        {
            Console.WriteLine("The canary sleeps in its small nest.");
        }

        public void MakeSound()
        {
            Console.WriteLine("Canary sings: Tweet Tweet!");
        }
    }
}