namespace HelloWorld;

public static class AnimalExtensions
{
    public static bool IsFarther(this BaseAnimal animal, BaseAnimal other)
    {
        return animal.X > other.X;
    }
}