namespace HelloWorld;

public class Turtle : BaseAnimal
{
    public bool IsHidden { get; private set; }

    public Turtle(string name) : base(name, 1)
    {
        Console.WriteLine("Создана черепаха");
        IsHidden = false;
    }

    public void Hide()
    {
        IsHidden = true;
        Console.WriteLine("Черепаха спряталась");
    }

    public void Show()
    {
        IsHidden = false;
        Console.WriteLine("Черепаха высунулась");
    }

    public override void Move()
    {
        if (IsHidden)
        {
            Console.WriteLine("Черепаха не двигается, потому что спрятана.");
            return;
        }

        base.Move();
    }

    protected override void Say()
    {
        Console.WriteLine("Пш-ш-ш!");
    }
}



























