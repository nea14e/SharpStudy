using HelloWorld.ServiceExample.Entity;
using HelloWorld.ServiceExample.ListFilters;

namespace HelloWorld.ServiceExample.Services;

public class DisabilitySheetService : BaseEntityService<DisabilitySheet, DisabilitySheetListFilter>
{
    protected override List<DisabilitySheet> FilterList(DisabilitySheetListFilter listFilter,
        IList<DisabilitySheet> list)
    {
        IEnumerable<DisabilitySheet> result = list;

        if (listFilter.DateFrom != null)
        {
            result = result.Where(d => d.EndDate >= listFilter.DateFrom);
        }

        if (listFilter.DateTo != null)
        {
            result = result.Where(d => d.StartDate <= listFilter.DateTo);
        }

        return result.ToList();
    }
}