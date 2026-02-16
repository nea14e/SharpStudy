var data = new List<string>()
{
    "Министерство сельского хозяйства",
    "Министерство транспорта",
    "Отдел развития сельского хозяйства Орловской области",
    "Отделение Центрального банка по Орловской области"
};
var filter = "Минист сель";

var results = new List<string>();
var filterWords = filter.Split(' ');
foreach (var dataItem in data)
{
    var dataWords = dataItem.Split(' ');
    // Все слова из filterWords должны начинаться
    // на что-то из dataWords
    var wasAllWordsFound = true;
    foreach (var filterWord in filterWords)
    {
        var wasWordFound = false;
        foreach (var dataWord in dataWords)
        {
            if (dataWord.ToUpper().StartsWith(filterWord.ToUpper()))
            {
                // Нашли слово
                wasWordFound = true;
                break;
            }
        }

        // Если НЕ нашли текущее слово filterWord в строке из data
        if (!wasWordFound)
        {
            wasAllWordsFound = false;
            break;
        }
    }

    // Если нашли все слова, то строка подходит:
    if (wasAllWordsFound)
    {
        results.Add(dataItem);
    }
}

Console.WriteLine("Поиск с пробелами (условие \"И\"): результаты:");
foreach (var result in results)
{
    Console.WriteLine(result);
}