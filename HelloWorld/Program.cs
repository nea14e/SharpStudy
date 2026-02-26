using HelloWorld;

var animals = new List<Animal>
{
    new Animal("Ники", 1.0m),
    new Animal("Вова", 1.1m)
};
for (var i = 0; i < 100; i++)
{
    foreach (var animal in animals)
    {
        animal.Move();
        Console.WriteLine($"{animal.Name}: {animal.GetX()}");
    }

    Console.WriteLine("=================================");
}