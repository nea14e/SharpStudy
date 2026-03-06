namespace HelloWorld;

public class Rectangle
{
    public Point BottomLeft;
    public Point TopRight;

    public Rectangle(Point bottomLeft, Point topRight)
    {
        if (bottomLeft.X >= topRight.X || bottomLeft.Y >= topRight.Y)
        {
            throw new ArgumentException("Левая нижняя точка прямоугольника" +
                                        " должна быть левее и ниже правой верхней:" +
                                        $" даны {bottomLeft} и {topRight}");
        }

        BottomLeft = bottomLeft;
        TopRight = topRight;
    }

    public override string ToString()
    {
        return $"{BottomLeft} - {TopRight}";
    }

    public bool Contains(Point point)
    {
        return point.X >= BottomLeft.X && point.X <= TopRight.X &&
               point.Y >= BottomLeft.Y && point.Y <= TopRight.Y;
    }

    public Rectangle? Intersect(Rectangle rectangle)
    {
        var left = Math.Max(BottomLeft.X, rectangle.BottomLeft.X);
        var bottom = Math.Max(BottomLeft.Y, rectangle.BottomLeft.Y);
        var right = Math.Min(TopRight.X, rectangle.TopRight.X);
        var top = Math.Min(TopRight.Y, rectangle.TopRight.Y);
        if (left < right && top < bottom)
        {
            return new Rectangle(
                new Point(left, bottom),
                new Point(right, top)
            );
        }

        return null;
    }

    public bool IsInRectanglesIntersection(Point point, Rectangle rectangle)
    {
        var intersection = Intersect(rectangle);
        if (intersection == null)
        {
            return false;
        }
        return intersection.Contains(point);
    }
}