double Sum(double first, double second)
{
    var result = first + second;
    return result;
}

void PrintSum(double x, double y)
{
    Console.WriteLine($"Сумма x + y = {Sum(x, y)}");
}

var result = Sum(100.0, 7.0);
Console.WriteLine($"sum = {result}");

PrintSum(2.0, 3.0);
PrintSum(4.0, 5.0);

// Тестовое сохранение