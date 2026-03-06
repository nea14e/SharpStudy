using HelloWorld;

var niki = new Turtle("Ники");
var vova = new Turtle("Вова");
var animals = new List<BaseAnimal>
{
    niki,
    vova,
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

Console.WriteLine("IsFarther(): " + niki.IsFarther(vova));

var fastestTurtle = animals.Where(animal => animal is Turtle)
    .OrderByDescending(turtle => turtle.X)
    .First();
Console.WriteLine($"Fastest turtle is {fastestTurtle.Name}");