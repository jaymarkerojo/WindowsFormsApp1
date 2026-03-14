using System;

namespace ConShape
{
    internal class Rectangle : Shape
    {
        public double Length { get; set; }
        public double Width { get; set; }

        public Rectangle(string name, string color, int noSide, double length, double width)
            : base(name, color, noSide)
        {
            Length = length;
            Width = width;
        }

        public override string ToString()
        {
            return "\nName: " + Name +
                   "\nColor: " + Color +
                   "\nNo. of Sides: " + NoSide +
                   "\nLength: " + Length +
                   "\nWidth: " + Width +
                   "\nArea of Rectangle: " + ComputeArea();
        }

        public override double ComputeArea()
        {
            return Length * Width;
        }
    }
}
