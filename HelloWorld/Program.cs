// See https://aka.ms/new-console-template for more information

using HelloWorld;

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
    switch (result)
    {
        case > 0:
            Console.WriteLine($"Результат деления положительный: {result}");
            break;
        case < 0:
            Console.WriteLine($"Результат деления отрицательный: {result}");
            break;
        default:
            Console.WriteLine($"Результат деления равен 0.");
            break;
    }
}
else
{
    // Команды, когда условие ложно
    Console.WriteLine("На 0 делить нельзя!");
}

var myInt = int.Parse(Console.ReadLine());
switch (myInt)
{
    case 0:
        Console.WriteLine("myInt равно 0");
        break;
    case 1:
        Console.WriteLine("myInt равно 1");
        break;
    case 2:
        Console.WriteLine("myInt равно 2");
        break;
    case 3:
        Console.WriteLine("myInt равно 3");
        break;
    default:
        Console.WriteLine("myInt другой");
        break;
}

Console.WriteLine("Введите a:");
var a = double.Parse(Console.ReadLine());
Console.WriteLine("Введите b:");
var b = double.Parse(Console.ReadLine());
Console.WriteLine("Введите c:");
var c = double.Parse(Console.ReadLine());

var D = b * b - 4.0 * a * c;
switch (D)
{
    case > 0.0:
    {
        var x1 = (-b + Math.Sqrt(D)) / (2.0 * a);
        var x2 = (-b - Math.Sqrt(D)) / (2.0 * a);
        Console.WriteLine($"2 корня: {x1} и {x2}");
        break;
    }
    case 0.0:
    {
        var x = -b / (2.0 * a);
        Console.WriteLine($"1 корень: {x}");
        break;
    }
    default:
        Console.WriteLine("Корней нет");
        break;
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

var signedNumber = int.Parse(Console.ReadLine());
Console.WriteLine(
    $"Число {signedNumber} "
    + (signedNumber > 0
        ? "положительно"
        : signedNumber < 0
            ? "отрицательно"
            : "равно 0")
);
Console.WriteLine(
    $"Число {signedNumber} "
    + signedNumber switch
    {
        > 0 => $"Число {signedNumber} положительно",
        < 0 => $"Число {signedNumber} отрицательно",
        _ => $"Число {signedNumber} равно 0"
    }
);

// Переменные для первого пользователя
var login = "nea14";
var password = "12345";
var birthdate = DateTime.Parse("1990-01-31");

// Переменные для второго пользователя
var login2 = "nea15";
var password2 = "23456";
var birthdate2 = DateTime.Parse("1990-02-28");

// Переменные для третьего пользователя
var login3 = "nea16";
var password3 = "34567";
var birthdate3 = DateTime.Parse("1990-03-01");

// ...

var myUser = new User();
myUser.Login = "nea17";
myUser.Password = "45678";
myUser.Birthdate = DateTime.Parse("1990-04-01");
Console.WriteLine(myUser.Login);
if (myUser.Birthdate < User.MinBirthdate)
{
    Console.WriteLine($"Дата рождения {myUser.Birthdate}" +
                      $" меньше разрешённого значения " +
                      $"{User.MinBirthdate}.");
}

if (myUser.Birthdate > User.MaxBirthdate)
{
    Console.WriteLine($"Дата рождения {myUser.Birthdate}" +
                      $" больше разрешённого значения " +
                      $"{User.MaxBirthdate}.");
}

if (string.IsNullOrWhiteSpace(myUser.Login))
{
    Console.WriteLine("Логин пуст или содержит одни пробелы.");
}

if (string.IsNullOrWhiteSpace(myUser.Password))
{
    Console.WriteLine("Пароль пуст или содержит одни пробелы.");
}

var myUserDescription = $"Логин: \"{myUser.Login}\", "
                        + $"пароль: \"{myUser.Password}\", "
                        + $"дата рождения: {myUser.Birthdate}.";
Console.WriteLine(myUserDescription);

var myUser2 = new User();
myUser2.Login = myUser.Login + "№2";
myUser2.Password = "45678";
myUser2.Birthdate = DateTime.Parse("1990-05-01");
Console.WriteLine($"Логин пользователя 1: {myUser.Login}\n" +
                  $"Логин пользователя 2: {myUser2.Login}.");

Console.WriteLine("Какой-то текст 123".Length);
var myStringAsObject = "Какой-то текст 123";
var lengthOfString = myStringAsObject.Length;
Console.WriteLine($"Длина строки \"{myStringAsObject}\"" +
                  $" равна {lengthOfString}");

// Строка в верхнем регистре: "КАКОЙ-ТО ТЕКСТ 123"
var myUpperString = myStringAsObject.ToUpper();
Console.WriteLine($"myUpperString: {myUpperString}");

// Строка в нижнем регистре: "какой-то текст 123"
var myLowerString = myStringAsObject.ToLower();
Console.WriteLine($"myLowerString: {myLowerString}");

// Мы можем и так:
Console.WriteLine("Какой-то текст 123".ToUpper());
// И даже так:
Console.WriteLine("Какой-то текст 123".ToUpper().ToLower());

var mySubstring = myStringAsObject.Substring(9, 5);
Console.WriteLine($"mySubstring: {mySubstring}");

Console.WriteLine(
    "Длина подстроки: " +
    myStringAsObject.Substring(9, 5)
        .ToUpper()
        .Length
);

if (myStringAsObject.Substring(9, 5)
        .ToUpper()
        .Length > 0)
{
    Console.WriteLine("Подстрока с крупными буквами" +
                      " имеет хотя бы один символ.");
}

Console.WriteLine();
Console.WriteLine("Пример строки");
Console.WriteLine(true);
Console.WriteLine(123.45m);

var dateTime1 = new DateTime(2026, 12, 31);
var dateTime2 = new DateTime(2026, 12, 31, 23, 59, 59);

Console.WriteLine($"Минимальное значение int: {int.MinValue}");
Console.WriteLine($"Максимальное значение int: {int.MaxValue}");