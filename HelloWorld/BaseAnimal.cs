namespace HelloWorld;

public abstract class BaseAnimal : INamedObject, IMovableObject  // Класс "Животное"
{
    private readonly string _name;  // Кличка
    public string Name => _name;

    private readonly decimal _speed;  // Скорость

    public decimal X { private set; get; }

    // Конструктор животного - действия при создании животного
    public BaseAnimal(string name, decimal speed)
    {
        _name = name;  // Запоминаем кличку
        _speed = speed;  // Запоминаем скорость
        X = 0.0m;  // Идём на старт
    }

    // Метод "Идти"
    public virtual void Move()
    {
        X += _speed;  // Увеличиваем X на Speed
        Say();  // Произносим что-нибудь
    }

    protected abstract void Say();
}































