namespace HelloWorld;

public class Dog : BaseAnimal
{
    public Dog(string name, decimal speed) : base(name, speed)
    {
    }

    protected override void Say()
    {
        Console.WriteLine("Гав!");
    }
}