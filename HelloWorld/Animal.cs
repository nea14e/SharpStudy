namespace HelloWorld;

public class Animal  // Класс "Животное"
{
    private readonly string _name;  // Кличка
    public string Name => _name;

    private readonly decimal _speed;  // Скорость

    private decimal _x;
    public decimal X
    {
        set => _x = value;
        get => _x;
    }

    // Конструктор животного - действия при создании животного
    public Animal(string name, decimal speed)
    {
        _name = name;  // Запоминаем кличку
        _speed = speed;  // Запоминаем скорость
        X = 0.0m;  // Идём на старт
    }

    // Метод "Идти"
    public void Move()
    {
        X += _speed;  // Увеличиваем X на Speed
    }
}

