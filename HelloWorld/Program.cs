using HelloWorld;

DeliveryTask? Function3(List<DeliveryTask> deliveryTasks)
{
    DeliveryTask? result = null; 
    foreach (var deliveryTask in deliveryTasks)
    {
        if (deliveryTask.Priority >= 3)
        {
            result = deliveryTask;
            break;
        }
    }

    return result;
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

var foundTask = Function3(data);
if (foundTask != null)
{
    Console.WriteLine($"found task: id: {foundTask.Id}" +
                      $"address: {foundTask.Address}," +
                      $" priority: {foundTask.Priority}");
}
else
{
    Console.WriteLine("No task found");
}