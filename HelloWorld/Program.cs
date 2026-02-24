using HelloWorld;

List<DeliveryTask> FilterTasks(
    List<DeliveryTask> deliveryTasks, Func<DeliveryTask, bool> condition
)
{
    var result = new List<DeliveryTask>();
    foreach (var deliveryTask in deliveryTasks)
    {
        if (condition(deliveryTask))
        {
            result.Add(deliveryTask);
        }
    }

    return result;
}

bool CheckPriority(DeliveryTask deliveryTask)
{
    return deliveryTask.Priority >= 3;
}

void PrintTaskList(string tag, List<DeliveryTask> deliveryTasks)
{
    foreach (var deliveryTask in deliveryTasks)
    {
        Console.WriteLine($"{tag}: task: id: {deliveryTask.Id}" +
                          $"address: {deliveryTask.Address}," +
                          $" priority: {deliveryTask.Priority}");
    }
}

var data = new List<DeliveryTask>()
{
    new()
    {
        Id = Guid.Parse("1114F61D-7E0E-4C24-BC2D-F975882C6111"),
        Address = "111 Main Street",
        Priority = 1
    },
    new()
    {
        Id = Guid.Parse("2224F61D-7E0E-4C24-BC2D-F975882C6222"),
        Address = "222 Main Street",
        Priority = 3
    },
    new()
    {
        Id = Guid.Parse("3334F61D-7E0E-4C24-BC2D-F975882C6333"),
        Address = "333 Main Street",
        Priority = 5
    },
    new()
    {
        Id = Guid.Parse("4444F61D-7E0E-4C24-BC2D-F975882C6444"),
        Address = "444 Main Street",
        Priority = 1
    }
};

PrintTaskList("Первоначальный список", data);
var foundTasks = FilterTasks(data, x => x.Priority >= 3);
PrintTaskList("Отфильтрованный список", foundTasks);

Func<int, int, int> sum = (x, y) => x + y;
Func<DeliveryTask, string, bool> tasksWithAddress =
    (task, address) => task.Address == address;
Action<DeliveryTask, string> setTaskAddress =
    (task, address) => task.Address = address;

var result = data.Where(x => x.Priority >= 3)
    .OrderByDescending(x => x.Priority)
    .ThenBy(x => x.Address)
    .ToList();
PrintTaskList("Список в результате Linq", result);