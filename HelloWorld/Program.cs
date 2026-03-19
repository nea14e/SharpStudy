using System.Data;
using System.Diagnostics;
using HelloWorld.ServiceExample.Entity;
using HelloWorld.ServiceExample.ListFilters;
using HelloWorld.ServiceExample.Services;

var personService = new PersonService();
Console.WriteLine("personService.GetList(null, null):");
var personList = personService.GetList(new PersonListFilter()
{
    Fio = null,
    BirthDate = null
});
foreach (var person in personList)
{
    Console.WriteLine(person);
}

personList = personService.GetList(new PersonListFilter()
{
    Fio = "Перв", 
    BirthDate = null
});
Console.WriteLine("personService.GetList(\"Перв\", null):");
foreach (var person in personList)
{
    Console.WriteLine(person);
}

personList = personService.GetList(new PersonListFilter()
{
    Fio = null,
    BirthDate = new DateOnly(1980, 1, 1)
});
Console.WriteLine("personService.GetList(null, new DateOnly(1980, 1, 1)):");
foreach (var person in personList)
{
    Console.WriteLine(person);
}

personList = personService.GetList(new PersonListFilter()
{
    Fio = "Перв",
    BirthDate = new DateOnly(1980, 1, 1)
});
Console.WriteLine("personService.GetList(\"Перв\", new DateOnly(1980, 1, 1)):");
foreach (var person in personList)
{
    Console.WriteLine(person);
}

var taras = new Person()
{
    Id = Guid.Parse("61AD28AB-EED5-4735-90B2-C97F40680003"),
    LastName = "Третий",
    FirstName = "Тарас",
    MiddleName = "Тарасович",
    BirthDate = new DateOnly(1980, 1, 1)
};
personService.Create(taras);
var tarasRead = personService.Read(taras.Id);
Debug.Assert(tarasRead.ToString() == taras.ToString());

var wrongPersonLastName = "Первый НЕПРАВИЛЬНЫЙ";
try
{
    personService.Create(new Person()
    {
        Id = Guid.Parse("61AD28AB-EED5-4735-90B2-C97F40680001"),
        LastName = wrongPersonLastName,
        FirstName = "Пётр",
        MiddleName = "Петрович",
        BirthDate = new DateOnly(1980, 1, 1)
    });

    throw new Exception($"Ошибка: \"{wrongPersonLastName}\" был успешно добавлен.");
}
catch (ConstraintException e)
{
    Console.WriteLine($"\"{wrongPersonLastName}\" не был добавлен, как и надо.");
}