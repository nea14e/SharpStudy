namespace HelloWorld;

public class Animal  // Класс "Животное"
{
    public readonly string Name;  // Кличка
    private readonly decimal _speed;  // Скорость
    private decimal _x;  // Координата

    // Конструктор животного - действия при создании животного
    public Animal(string name, decimal speed)
    {
        Name = name;  // Запоминаем кличку
        _speed = speed;  // Запоминаем скорость
        _x = 0.0m;  // Идём на старт
    }

    // Метод "Идти"
    public void Move()
    {
        _x += _speed;  // Увеличиваем X на Speed
    }

    // Метод "Узнать координату"
    public decimal GetX()
    {
        return _x;
    }
}

