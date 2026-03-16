namespace HelloWorld;

public class UniversalGenerator
{
    public T Generate<T>()
        where T : new()
    {
        return new T();
    }
}