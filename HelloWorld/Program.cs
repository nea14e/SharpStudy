using HelloWorld;

List<DeliveryTask> FilterPriorityTasks(List<DeliveryTask> deliveryTasks)
{
    var result = new List<DeliveryTask>(); 
    foreach (var deliveryTask in deliveryTasks)
    {
        if (deliveryTask.Priority >= 3)
        {
            result.Add(deliveryTask);
        }
    }

    return result;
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

void AddNewTask(List<DeliveryTask> deliveryTasks)
{
    var newTask = new DeliveryTask();
    newTask.Id = Guid.NewGuid();
    newTask.Address = Console.ReadLine() ?? "<Адрес не указан>";
    newTask.Priority = int.Parse(Console.ReadLine() ?? "1");
    deliveryTasks.Add(newTask);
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
var foundTasks = FilterPriorityTasks(data);
PrintTaskList("Отфильтрованный список", foundTasks);