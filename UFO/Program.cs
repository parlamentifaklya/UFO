TextFileReader reader = new TextFileReader("input.txt");
reader.ReadDouble(out double x);
reader.ReadDouble(out double y);
reader.ReadDouble(out double z);
reader.ReadDouble(out double r);

Circle circle = new Circle(new Point(x, y, z), r);

reader.ReadInt(out int n);
List<Point> points = Enumerable.Range(0, n).Select(i =>
{
    reader.ReadDouble(out x);
    reader.ReadDouble(out y);
    reader.ReadDouble(out z);
    //Console.WriteLine("" + x + " " + y + " " + z);
    return new Point(x, y, z);
}).ToList();

Console.WriteLine(points.Count(x => circle.Contains(x)));