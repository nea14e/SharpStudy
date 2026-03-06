namespace HelloWorld;

public class Point
{
    public double X;
    public double Y;

    public Point(double x, double y)
    {
        X = x;
        Y = y;
        Console.WriteLine($"Создана точка: {X}, {Y}");
    }

    public Point SetXy(double x, double y)
    {
        X = x;
        Y = y;
        return this;
    }

    public Point Reset()
    {
        X = 0;
        Y = 0;
        return this;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}