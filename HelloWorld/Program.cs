using HelloWorld;

var point1 = new Point();
point1.PrintMe();

var point2 = new Point(3.0, 4.0);
point2.Y = 5.0;
point2.PrintMe();

Console.WriteLine($"Общее количество созданных точек: {Point.Count}");

Console.WriteLine("SettingsSingleton: Id: " + SettingsSingleton.GetInstance().Id);
Console.WriteLine("SettingsSingleton: Id: " + SettingsSingleton.GetInstance().Id);
Console.WriteLine("SettingsSingleton: Id: " + SettingsSingleton.GetInstance().Id);