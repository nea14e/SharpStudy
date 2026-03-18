using System.Data;
using HelloWorld.ServiceExample.CommonExtensions;
using HelloWorld.ServiceExample.Entity;

namespace HelloWorld.ServiceExample.Services;

public class PersonService
{
    private static readonly IList<Person> Persons = new List<Person>()
    {
        new Person()
        {
            Id = Guid.Parse("61AD28AB-EED5-4735-90B2-C97F40680001"),
            LastName = "Первый",
            FirstName = "Пётр",
            MiddleName = "Петрович",
            BirthDate = new DateOnly(1980, 1, 1)
        },
        new Person()
        {
            Id = Guid.Parse("61AD28AB-EED5-4735-90B2-C97F40680002"),
            LastName = "Второй",
            FirstName = "Василий",
            MiddleName = "Васильевич",
            BirthDate = new DateOnly(1980, 2, 2)
        }
    };

    public List<Person> GetList(string? fio, DateOnly? birthDate)
    {
        IEnumerable<Person> result = Persons;
        if (!string.IsNullOrEmpty(fio))
        {
            result = result.Where(p =>
                $"{p.LastName} {p.FirstName} {p.MiddleName}"
                    .ToUpper()
                    .Contains(fio.ToUpper())
            );
        }

        if (birthDate != null)
        {
            result = result.Where(p => p.BirthDate == birthDate);
        }

        return result.ToList();
    }

    public void Create(Person person)
    {
        var existing = Persons.FirstOrDefault(p => p.Id == person.Id);
        if (existing != null)
        {
            throw new ConstraintException($"Запись с таким Id уже существует: {person.Id}");
        }

        Persons.Add(person);
    }

    public Person Read(Guid id)
    {
        var person = Persons.FirstOrDefault(p => p.Id == id);
        if (person == null)
        {
            throw new KeyNotFoundException($"Запись с таким Id не найдена: {id}");
        }

        return person;
    }

    public void Update(Person person)
    {
        var existingPersonIndex = Persons.IndexOf(p => p.Id == person.Id);
        if (existingPersonIndex == -1)
        {
            throw new KeyNotFoundException($"Запись с таким Id не найдена: {person.Id}");
        }

        Persons[existingPersonIndex] = person;
    }

    public void Delete(Guid id)
    {
        var person = Persons.FirstOrDefault(p => p.Id == id);
        if (person == null)
        {
            throw new KeyNotFoundException($"Запись с таким Id не найдена: {id}");
        }

        Persons.Remove(person);
    }
}