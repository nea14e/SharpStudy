namespace HelloWorld;

public class DogBox
{
    private readonly Dog _dog;

    public DogBox(Dog dog)
    {
        _dog = dog;
    }

    public Dog Get()
    {
        return _dog;
    }
}