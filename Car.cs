using System;
using System.Drawing;
namespace Practice
{
    abstract class Shape
    {
        string name;

        public Shape(string name)
        {
            this.name = name;
        }
        abstract public double GetArea();
        
        public void PrintInfo()
        {
            System.Console.WriteLine(name);
            System.Console.WriteLine("Area: " + GetArea());
        }
    }
    
}