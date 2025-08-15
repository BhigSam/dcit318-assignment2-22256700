using System;

namespace ShapeAreaApp
{
    // The purpose of this code is to demonstrate how to calculate the area of different shapes using inheritance and polymorphism in C#. 
    public abstract class Shape
    {
        public abstract double GetArea(); // Abstract method
    }

    // Derived class: Circle
    public class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(double radius)
        {
            Radius = radius;
        }

        public override double GetArea()
        {
            return Math.PI * Radius * Radius;
        }
    }

    // Derived class: Rectangle
    public class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public override double GetArea()
        {
            return Width * Height;
        }
    }

    // Main Program
    class Program
    {
        static void Main(string[] args)
        {
            // Create a Circle object
            Circle circle = new Circle(5.0); // Radius = 5
            Console.WriteLine($"Area of the Circle: {circle.GetArea():F2}");

            // Create a Rectangle object
            Rectangle rectangle = new Rectangle(4.0, 6.0); // Width = 4, Height = 6
            Console.WriteLine($"Area of the Rectangle: {rectangle.GetArea():F2}");

            Console.ReadLine(); // Keeps the console window open
        }
    }
}
