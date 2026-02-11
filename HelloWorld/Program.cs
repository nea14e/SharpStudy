using HelloWorld;

User? user = null;

user ??= new User();

Console.WriteLine($"user Numbers Count: " +
                  $"{user.Numbers?.Count ?? 0}");
