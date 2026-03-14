using System;

namespace ConShape
{
    internal class Square : Shape
    {
        public double SideLength { get; set; }

        public Square(string name, string color, int noSide, double sideLength)
            : base(name, color, noSide)
        {
            SideLength = sideLength;
        }

        public override string ToString()
        {
            return "\nName: " + Name +
                   "\nColor: " + Color +
                   "\nNo. of Sides: " + NoSide +
                   "\nLength of One Side: " + SideLength +
                   "\nArea of Square: " + ComputeArea();
        }

        public override double ComputeArea()
        {
            return Math.Pow(SideLength, 2);
        }
    }
}
