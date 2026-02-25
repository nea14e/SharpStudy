using HelloWorld;

var point1 = new Point();
point1.SetX(1.0)
    .PrintMe()
    .SetXy(2.0, 3.0)
    .PrintMe();

var point2 = new Point();
point2.SetXy(4.0, 5.0);
point2.PrintMe();

point1.SetX(point2.X + 100.0);
point1.PrintMe();

var point3 = new Point(6.0, 7.0);
point3.PrintMe();

var point4 = new Point();
point4.X = 888;
point4.Y = 999;
point4.PrintMe();

var points = new List<Point> { point1, point2, point3, point4 };
foreach (var point in points)
{
    point.PrintMe();
}