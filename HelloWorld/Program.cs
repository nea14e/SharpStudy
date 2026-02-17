using HelloWorld;

var dividend = 100;
var divisor = 0;
try
{
    if (divisor == 100)
    {
        throw new DivideOn100Exception();
    }
    var result = dividend / divisor;
    Console.WriteLine(result);
}
catch (DivideByZeroException e)
{
    Console.WriteLine($"Ошибка: нельзя делить на 0! {e}");
}
catch (Exception e)
{
    Console.WriteLine($"Ошибка другого вида: {e}");
}
finally
{
    Console.WriteLine("Это будет выполнено в любом случае");
}

