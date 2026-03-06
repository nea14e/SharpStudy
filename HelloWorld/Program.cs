using HelloWorld;

var point1 = new Point(1.1, 2.2);
Console.WriteLine(point1);

var point2 = new Point(1.0, 2.0);
var point3 = new Point(10.0, 20.0);
var rectangle = new Rectangle(point2, point3);
Console.WriteLine(rectangle);
Console.WriteLine(rectangle.Contains(point1));

// Пересечение пересекающихся прямоугольников
var rectangle2 = new Rectangle(
    new Point(5.0, 6.0),
    new Point(50.0, 60.0)
);
var intersection = rectangle.Intersect(rectangle2);
Console.WriteLine("rectangle.Intersect(rectangle2): " + intersection);

// Пересечение НЕпересекающихся прямоугольников
var rectangle3 = new Rectangle(
    new Point(1000.0, 2000.0),
    new Point(1001.0, 2001.0)
);
var intersection2 = rectangle.Intersect(rectangle3);
Console.WriteLine("rectangle.Intersect(rectangle3): " + intersection2);
