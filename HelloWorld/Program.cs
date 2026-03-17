using HelloWorld.ServiceExample.Services;

var personService = new PersonService();
Console.WriteLine("personService.GetList(null, null):");
var personList = personService.GetList(null, null);
foreach (var person in personList)
{
    Console.WriteLine(person);
}

personList = personService.GetList("Перв", null);
Console.WriteLine("personService.GetList(\"Перв\", null):");
foreach (var person in personList)
{
    Console.WriteLine(person);
}

personList = personService.GetList(null, new DateOnly(1980, 1, 1));
Console.WriteLine("personService.GetList(null, new DateOnly(1980, 1, 1)):");
foreach (var person in personList)
{
    Console.WriteLine(person);
}

personList = personService.GetList("Перв", new DateOnly(1980, 1, 1));
Console.WriteLine("personService.GetList(\"Перв\", new DateOnly(1980, 1, 1)):");
foreach (var person in personList)
{
    Console.WriteLine(person);
}