using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConShape
{
    internal class Circle:Shape
    {
        public double Radius { get; set; }

        public Circle(string name, string color, double radius, double v)
            : base("Circle", color, 0)
        {
            Radius = radius;
        }
        public override string ToString()
        {
            return "\nName: " + base.Name +
                   "\nColor: " + base.Color +
                   "\nNo. of Sides: " + base.NoSide +
                   "\nRadius: " + this.Radius +
                   "\nArea of a Circle: " + this.ComputeArea();
        }
        public override double ComputeArea()
        {
            return Math.PI * Radius * Radius;
        }
    }
}
