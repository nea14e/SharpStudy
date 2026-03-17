using HelloWorld.ServiceExample.Entity;

namespace HelloWorld.ServiceExample.Services;

public class PersonService
{
    private static readonly IEnumerable<Person> Persons = new List<Person>()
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
}