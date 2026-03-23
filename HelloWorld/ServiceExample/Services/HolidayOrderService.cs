using HelloWorld.ServiceExample.Entity;
using HelloWorld.ServiceExample.ListFilters;

namespace HelloWorld.ServiceExample.Services;

public class HolidayOrderService : BaseOrderService<HolidayOrder, HolidayOrderListFilter>
{
    public override List<HolidayOrder> GetList(HolidayOrderListFilter listFilter)
    {
        var list1 = base.FilterList(listFilter, Entities);
        var list2 = FilterList(listFilter, list1);
        return list2;
    }

    protected override List<HolidayOrder> FilterList(HolidayOrderListFilter listFilter, IList<HolidayOrder> list)
    {
        IEnumerable<HolidayOrder> result = list;
        if (listFilter.StartDate != null)
        {
            result = result.Where(x => x.EndDate >= listFilter.StartDate);
        }

        if (listFilter.EndDate != null)
        {
            result = result.Where(x => x.StartDate <= listFilter.EndDate);
        }

        return result.ToList();
    }
}