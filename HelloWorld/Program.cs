var strings = new List<string>
{
    "Olga",
    "Nika",
    "Nastya",
    "Nikita"
};
var query = "Ni";

var result = new List<string>();
foreach (var str in strings)
{
    if (str.StartsWith(query))
    {
        result.Add(str);
    }
}

var data = new List<string>()
{
    "Нулевое", "Первое", "Второе", "Третье", "Четвёртое"
};
var toFind = new List<string>()
{
    "Четвёртое", "Второе", "Несуществующее"
};
// Тогда результат должен быть
// 4, 2, -1

var results = new List<int>();
foreach (var item in toFind)
{
    // Найти номер элемента item в списке data
    var indexInData = 0;
    var wasFound = false;
    foreach (var itemInData in data)
    {
        if (itemInData == item)
        {
            // Положить номер в results
            results.Add(indexInData);
            wasFound = true;
        }

        indexInData++;
    }
    
    // Здесь мы можем понять, нашли ли мы item в data
    if (!wasFound)
    {
        results.Add(-1);
    }
}

var stringResults = string.Join(", ", results);
Console.WriteLine("Индексы элементов toFind в data:");
Console.WriteLine(stringResults); 