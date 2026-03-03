using HelloWorld;

var animals = new List<BaseAnimal>
{
    new Turtle("Ники"),
    new Turtle("Вова"),
    new Turtle("Панцирный друг"),
    new Dog("Шарик", 10.0m)
};
var random = new Random();
for (var i = 0; i < 100; i++)
{
    foreach (var animal in animals)
    {
        if (animal is Turtle turtle)
        {
            if (random.Next(100) <= 30)
            {
                if (turtle.IsHidden)
                {
                    turtle.Show();
                }
                else
                {
                    turtle.Hide();
                }
            }
        }
        animal.Move();
        Console.WriteLine($"{animal.Name}: {animal.X}");
    }

    Console.WriteLine("=================================");
}