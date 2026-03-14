internal class Shape
{
    public Shape() { }  

    public Shape(string name, string color, int noSide)
    {
        this.Name = name;
        this.Color = color;
        this.NoSide = noSide;
    }

    public string Name { get ; set ; }
    public string Color { get ; set; }
    public int NoSide { get; set; }

    public override string ToString()
    {
        return "\nName: " + this.Name +
               "\nColor: " + this.Color +
               "\nNo. of Sides: " + this.NoSide +
               "\nArea: " + ComputeArea();
    }

    public virtual double ComputeArea()
    {
        return 0.0;
    }
}
