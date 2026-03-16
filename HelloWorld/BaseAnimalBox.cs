namespace HelloWorld;

public class BaseAnimalBox
{
    private readonly BaseAnimal _animal;

    public BaseAnimalBox(BaseAnimal animal)
    {
        _animal = animal;
    }

    public BaseAnimal Get()
    {
        return _animal;
    }
}