// See https://aka.ms/new-console-template for more information

string hello = "Hello, World!";
Console.WriteLine(hello);
hello = hello + " - 2!";
Console.WriteLine(hello);
hello = hello + " - 3!";
Console.WriteLine(hello);

// hello + "4" = "Строка 123";  // Так нельзя

// Типы данных:
int myNumber = 42; // Целое число
double myDouble = 42.001; // Число с точкой (очень большие/маленькие числа)
decimal myDecimal = 42.001m; // Число с точкой (точное хранение)
string myString = "Значение переменной myNumber равно " + myNumber; // Текст
bool myBool = true; // Логическое значение (true/false)
byte myByte = 255;

Console.WriteLine("Введите первое число:");
var number1 = int.Parse(Console.ReadLine());
Console.WriteLine("Введите второе число:");
var number2 = int.Parse(Console.ReadLine());
var arithmeticMean = (number1 + number2) / 2.0;
Console.WriteLine($"Среднее арифметическое чисел {number1} " +
                  $"и {number2} равно {arithmeticMean}");

Console.WriteLine($"Вы только что ввели \"{Console.ReadLine()}\"");

// Это однострочный комментарий

/* Это
 * многострочный
 * комментарий
 */

Console.WriteLine("Введите делимое:");
var divisible = int.Parse(Console.ReadLine());
Console.WriteLine("Введите делитель:");
var divider = int.Parse(Console.ReadLine());

if (divider != 0)
{
    // Команды, когда условие истинно
    var result = divisible / (double)divider;
    if (result > 0)
    {
        Console.WriteLine($"Результат деления положительный: {result}");
    }
    else if (result < 0)
    {
        Console.WriteLine($"Результат деления отрицательный: {result}");
    }
    else
    {
        Console.WriteLine($"Результат деления равен 0.");
    }
}
else
{
    // Команды, когда условие ложно
    Console.WriteLine("На 0 делить нельзя!");
}

var myInt = int.Parse(Console.ReadLine());
if (myInt == 0)
{
    Console.WriteLine("myInt равно 0");
}
else if (myInt == 1)
{
    Console.WriteLine("myInt равно 1");
}
else if (myInt == 2)
{
    Console.WriteLine("myInt равно 2");
}
else if (myInt == 3)
{
    Console.WriteLine("myInt равно 3");
}
else
{
    Console.WriteLine("myInt другой");
}

Console.WriteLine("Введите a:");
var a = double.Parse(Console.ReadLine());
Console.WriteLine("Введите b:");
var b = double.Parse(Console.ReadLine());
Console.WriteLine("Введите c:");
var c = double.Parse(Console.ReadLine());

var D = b * b - 4.0 * a * c;
if (D > 0.0)
{
    var x1 = (-b + Math.Sqrt(D)) / (2.0 * a);
    var x2 = (-b - Math.Sqrt(D)) / (2.0 * a);
    Console.WriteLine($"2 корня: {x1} и {x2}");
}
else
{
    if (D == 0.0)
    {
        var x = -b / (2.0 * a);
        Console.WriteLine($"1 корень: {x}");
    }
    else
    {
        Console.WriteLine("Корней нет");
    }
}

var isLoading = true;
if (isLoading)
{
    Console.WriteLine("Подождите, идёт загрузка");
}

var tasksCount = 5;
var hasPendingTasks = tasksCount > 0;

var orderState = "Черновик";
var startDate = DateTime.Parse("2026-01-01");
var endDate = DateTime.Parse("2026-01-31");
if (orderState == "Черновик" || orderState == "На утверждение")
{
    Console.WriteLine("Приказ можно удалить");
}

if (orderState == "Утверждён" && startDate < DateTime.Now)
{
    Console.WriteLine("Приказ ещё не вступил в силу");
}

if (orderState == "Утверждён" &&
    startDate >= DateTime.Now && endDate <= DateTime.Now)
{
    Console.WriteLine("Приказ сейчас действует");
}

if (orderState != "Удалён" && orderState != "В архиве")
{
    Console.WriteLine("Приказ можно видеть в списке приказов");
}

if (!(orderState == "Удалён" || orderState == "В архиве"))
{
    Console.WriteLine("Приказ можно видеть в списке приказов (№2)");
}

var dateTime = DateTime.Parse("31.12.2026 23:59:59");
Console.WriteLine(dateTime);