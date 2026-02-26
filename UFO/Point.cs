using System.Runtime.CompilerServices;

class Point
{
    private double x, y, z;
    public Point(double x, double y, double z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public double X { get => x; }
    public double Y { get => y; }
    public double Z { get => z; }

    public double Distance(Point q)
    {
        return Math.Pow(q.x - this.x, 2) + Math.Pow(q.y - this.y, 2) + Math.Pow(q.z - this.z, 2);
    }

    public static double Distance(Point p, Point q)
    {
        return Math.Sqrt(Math.Pow(q.x - p.x, 2) + Math.Pow(q.y - p.y, 2) + Math.Pow(q.z - p.z, 2));
    }
}