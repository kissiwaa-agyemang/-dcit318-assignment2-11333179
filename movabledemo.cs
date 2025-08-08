using System;

namespace MovableDemo
{
    // Interface definition
    public interface IMovable
    {
        void Move();
    }

    // Class Car implementing IMovable
    public class Car : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Car is moving");
        }
    }

    // Class Bicycle implementing IMovable
    public class Bicycle : IMovable
    {
        public void Move()
        {
            Console.WriteLine("Bicycle is moving");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Creating instances of Car and Bicycle
            IMovable car = new Car();
            IMovable bicycle = new Bicycle();
            
            // Calling Move method on each instance
            car.Move();       // Output: Car is moving
            bicycle.Move();   // Output: Bicycle is moving

            // Keep the console window open
            Console.ReadLine();
        }
    }
}