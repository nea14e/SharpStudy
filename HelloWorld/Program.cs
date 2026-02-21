try
{
    PrintDivision(3, 0); // Тут будет ошибка
}
catch (DivideByZeroException exception)
{
    Console.WriteLine($"Ошибка перехвачена: {exception.Message}\n" +
                      $"Стек ошибки:\n{exception.StackTrace}");
}

int Divide(int first, int second)
{
    var divisionResult = first / second;
    return divisionResult;
}

void PrintDivision(int x, int y)
{
        Console.WriteLine($"Частное x / y = {Divide(x, y)}");
}

var result = Divide(100, 7);
Console.WriteLine($"sum = {result}");

PrintDivision(2, 3);
PrintDivision(4, 5);

// Тестовое сохранение