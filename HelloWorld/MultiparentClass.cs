namespace HelloWorld;

public interface Class1
{
    public void Method1()
    {
        Console.WriteLine("Class1");
    }
}

public class Class2
{
    public void Method1()
    {
        Console.WriteLine("Class2");
    }
}

public interface Interface1
{
    void Method1();  // Нет логики - нет конфликта
}

public interface Interface2
{
    void Method1();  // Нет логики - нет конфликта
}

public class ChildClass : Interface1, Interface2
{
    public void Method1()
    {
        Console.WriteLine("ChildClass");
    }
}

