class Circle
{
    class WrongRadiusException : Exception
    {
        public WrongRadiusException(string message) : base("Wrong Radius: " + message) { }
    }

    private Point center;
    private double radius;
    public Circle(Point center, double radius)
    {
        if (radius < 0) throw new WrongRadiusException(radius.ToString());
        this.center = center;
        this.radius = radius;
    }

    public Point Center { get => center; }
    public double Radius { get => radius; }

    public bool Contains(Point q)
    {
        return center.Distance(q) <= radius;
    }
}