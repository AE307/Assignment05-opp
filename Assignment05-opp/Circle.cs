using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment05_opp
{
    internal class Circle : ICircle
    {
        public double Radius { get; set; }
        public double Area { get; set; }
        public Circle(double radius)
        {
            Radius = radius;
            Area = Math.PI * Radius * Radius;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Circle");
            Console.WriteLine($"Radius: {Radius}");
            Console.WriteLine($"Area: {Area}");
            Console.WriteLine("---------------------------");
        }
    }
}
