namespace HelloWorld;

public class UniversalBox<TAnimal>
    where TAnimal : BaseAnimal
{
    private readonly TAnimal _animal;

    public UniversalBox(TAnimal animal)
    {
        _animal = animal;
    }

    public string GetAnimalName()
    {
        return _animal.Name;
    }

    public TAnimal Get()
    {
        return _animal;
    }
}