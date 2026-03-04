namespace HelloWorld;

public class Point
{
    public static int Count;

    public readonly int Number;
    public double X;
    public double Y;

    public Point()
    {
        Count++;
        Number = Count;
        Console.WriteLine($"Создана точка № {Number} с 0, 0");
    }

    public Point(double x, double y)
    {
        X = x;
        Y = y;
        Count++;
        Number = Count;
        Console.WriteLine($"Создана точка № {Number}: {X}, {Y}");
    }

    public Point PrintMe()
    {
        Console.WriteLine($"Точка № {Number}: X: {X}, Y: {Y}");
        return this;
    }
}