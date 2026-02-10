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

for (var i = 0; i < usersList.Count; ++i)
{
    var user = usersList[i];
    Console.WriteLine($"Пользователь в списке: " +
                      $"{user.Login} {user.Password} " +
                      $"{user.Birthdate}");
}


var isSuccess = false;
for (var i = 0; i < 3; i++)
{
    Console.WriteLine($"Попытка № {i + 1}");
    if (Console.ReadLine() == "Success")
    {
        isSuccess = true;
        break;
    }
}

if (isSuccess)
{
    Console.WriteLine("Всё успешно завершено.");
}
else
{
    Console.WriteLine("Все попытки завершились с ошибками.");
}

isSuccess = false;
for (var i = 3; i > 0;)
{
    Console.WriteLine($"Попытка № {i}");
    var result = Console.ReadLine();
    if (result == "Success")
    {
        isSuccess = true;
        break;
    }

    if (result != "Skip")
    {
        i--;
    }
}

if (isSuccess)
{
    Console.WriteLine("Всё успешно завершено.");
}
else
{
    Console.WriteLine("Все попытки завершились с ошибками.");
}

Console.WriteLine("Выполнить действие? Введите y/n:");
var input = Console.ReadLine();
while (input != "y" && input != "n")
{
    Console.WriteLine("Повторите ввод:");
    input = Console.ReadLine();
}

if (input == "y")
{
    Console.WriteLine("Выбрано ДА");
}
else
{
    Console.WriteLine("Выбрано НЕТ");
}