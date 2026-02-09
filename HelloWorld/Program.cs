using HelloWorld;

var usersList = new List<User>();

var user1 = new User();
user1.Login = "nea14";
user1.Password = "12345";
usersList.Add(user1);

var user2 = new User();
user2.Login = "nea15";
user2.Password = "23456";
usersList.Add(user2);

Console.WriteLine($"Всего пользователей в списке: {usersList.Count}");

if (usersList.Contains(user1))
{
    Console.WriteLine("Элемент user1 есть в списке usersList");
}
usersList.Insert(0, user1);
usersList.RemoveAt(2);

foreach (var user in usersList)
{
    if (user.Login == "nea15")
    {
        var loginMessage = "У пользователя особый логин.";
        Console.WriteLine(loginMessage);
        continue;
    }
    Console.WriteLine($"Пользователь в списке: " +
                      $"{user.Login} {user.Password} " +
                      $"{user.Birthdate}");
}

Console.WriteLine("Код после цикла");