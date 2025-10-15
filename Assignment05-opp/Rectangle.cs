using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment05_opp
{
    internal class Rectangle : IRectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }
        public double Area { get; set; }
        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
            Area = Length * Width;
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Shape: Rectangle");
            Console.WriteLine($"Length: {Length}");
            Console.WriteLine($"Width: {Width}");
            Console.WriteLine($"Area: {Area}");
            Console.WriteLine("---------------------------");
        }
    }
}
