using HelloWorld.ServiceExample.Entity;
using HelloWorld.ServiceExample.ListFilters;

namespace HelloWorld.ServiceExample.Services;

public class PersonService : BaseEntityService<Person, PersonListFilter>
{
    public PersonService()
    {
        Entities = new List<Person>()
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
    }
    
    protected override List<Person> FilterList(PersonListFilter listFilter, IList<Person> list)
    {
        IEnumerable<Person> result = list;
        if (!string.IsNullOrEmpty(listFilter.Fio))
        {
            result = result.Where(p =>
                $"{p.LastName} {p.FirstName} {p.MiddleName}"
                    .ToUpper()
                    .Contains(listFilter.Fio.ToUpper())
            );
        }

        if (listFilter.BirthDate != null)
        {
            result = result.Where(p => p.BirthDate == listFilter.BirthDate);
        }

        return result.ToList();
    }
}