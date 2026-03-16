using HelloWorld;

var niki = new Turtle("Ники");
var nikiBox = new TurtleBox(niki);
var unboxedNiki = nikiBox.Get();
unboxedNiki.Hide();

var vova = new Turtle("Вова");
var vovaBox = new UniversalBox<Turtle>(vova);
var unboxedVova = vovaBox.Get();

var sharik = new Dog("Шарик", 10.0m);
var sharikBox = new UniversalBox<Dog>(sharik);
var unboxedSharik = sharikBox.Get();


var unboxedVovaCasted = (Turtle)unboxedVova;

var animals = new List<BaseAnimal>
{
    unboxedNiki,
    unboxedVova,
    new Turtle("Панцирный друг"),
    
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


var generator = new UniversalGenerator();
Console.WriteLine("Generate() 1: " + generator.Generate<int>());
Console.WriteLine("Generate() 2: " + generator.Generate<bool>());
Console.WriteLine("Generate() 3: " + generator.Generate<Guid>());

var generator2 = new UniversalGenerator();
Console.WriteLine("Generate()-2 1: " + generator2.Generate<UniversalGenerator>());
Console.WriteLine("Generate()-2 2: " + generator2.Generate<UniversalGenerator>());
Console.WriteLine("Generate()-2 3: " + generator2.Generate<UniversalGenerator>());
var generatedGenerator = generator2.Generate<UniversalGenerator>();
Console.WriteLine("Super-Generate(): " + generatedGenerator.Generate<int>());