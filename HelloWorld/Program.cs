// See https://aka.ms/new-console-template for more information

string hello = "Hello, World!";
Console.WriteLine(hello);
hello = hello + " - 2!";
Console.WriteLine(hello);
hello = hello + " - 3!";
Console.WriteLine(hello);

// hello + "4" = "Строка 123";  // Так нельзя

// Типы данных:
int myNumber = 42;  // Целое число
double myDouble = 42.001;  // Число с точкой (очень большие/маленькие числа)
decimal myDecimal = 42.001m;  // Число с точкой (точное хранение)
string myString = "Значение переменной myNumber равно " + myNumber; // Текст
bool myBool = true;  // Логическое значение (true/false)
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
    var result = divisible / divider;
    if (result > 0)
    {
        Console.WriteLine($"Результат деления положительный: {result}");
    }
    else
    {
        if (result < 0)
        {
            Console.WriteLine($"Результат деления отрицательный: {result}");
        }
        else
        {
            Console.WriteLine($"Результат деления равен 0.");
        }
    }
}
else
{
    // Команды, когда условие ложно
    Console.WriteLine("На 0 делить нельзя!");
}