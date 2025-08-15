using System;

namespace MovableApp
{
    // This is used to demonsstraate moable objects in C#.
    interface IMovable
    {
        void Move();
    }

    // Car class implementing IMovable
    class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    // Bicycle class implementing IMovable
    class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    // Program class with Main method
    class Program
    {
        static void Main(string[] args)
        {
            // Create instances
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();

            // Call Move method
            car.Move();
            bicycle.Move();

            // Keep console window open
            Console.ReadLine();
        }
    }
}
