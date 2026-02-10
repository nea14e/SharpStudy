List<int>? numbers = null;

int? sum = 0;
if (numbers == null || numbers.Count == 0)
{
    sum = null;
}
else
{
    foreach (var number in numbers)
    {
        sum += number;
    }
}

if (sum == null)
{
    Console.WriteLine("Список пуст.");
}
else
{
    Console.WriteLine($"Сумма чисел равна {sum}");
}

