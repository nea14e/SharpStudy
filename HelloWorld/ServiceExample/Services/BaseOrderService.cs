using HelloWorld.ServiceExample.Entity;
using HelloWorld.ServiceExample.ListFilters;

namespace HelloWorld.ServiceExample.Services;

public class BaseOrderService<TEntity, TListFilter>
    : BaseEntityService<TEntity, TListFilter>
    where TEntity : BaseOrder
    where TListFilter : BaseOrderListFilter
{
    protected override List<TEntity> FilterList(TListFilter listFilter, IList<TEntity> list)
    {
        IEnumerable<TEntity> result = list;
        if (!string.IsNullOrEmpty(listFilter.Number))
        {
            result = result.Where(x => x.Number == listFilter.Number);
        }

        if (listFilter.DateFrom != null)
        {
            result = result.Where(x => x.Date >= listFilter.DateFrom);
        }

        if (listFilter.DateTo != null)
        {
            result = result.Where(x => x.Date <= listFilter.DateTo);
        }

        if (!string.IsNullOrEmpty(listFilter.EmployeeFio))
        {
            result = result.Where(x =>
                $"{x.Employee.LastName} {x.Employee.FirstName} {x.Employee.MiddleName}"
                    .ToUpper()
                    .Contains(listFilter.EmployeeFio.ToUpper())
            );
        }

        if (!string.IsNullOrEmpty(listFilter.AuthorFio))
        {
            result = result.Where(x =>
                $"{x.Author.LastName} {x.Author.FirstName} {x.Author.MiddleName}"
                    .ToUpper()
                    .Contains(listFilter.AuthorFio.ToUpper())
            );
        }

        return result.ToList();
    }
}