namespace HelloWorld;

public class Point
{
    public double X;
    public double Y;

    public Point()
    {
        Console.WriteLine("Создана точка с 0, 0");
    }

    public Point(double x, double y)
    {
        X = x;
        Y = y;
        Console.WriteLine($"Создана точка: {X}, {Y}");
    }

    public Point SetX(double x)
    {
        X = x;
        return this;
    }

    public Point SetY(double y)
    {
        Y = y;
        return this;
    }

    public Point SetXy(double x, double y)
    {
        SetX(x);
        SetY(y);
        return this;
    }

    public Point Reset()
    {
        SetX(0.0);
        SetY(0.0);
        return this;
    }

    public Point PrintMe()
    {
        Console.WriteLine($"X: {X}, Y: {Y}");
        return this;
    }
}