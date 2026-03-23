using HelloWorld.ServiceExample.Entity;
using HelloWorld.ServiceExample.ListFilters;

namespace HelloWorld.ServiceExample.Services;

public class AppointmentOrderService
    : BaseOrderService<AppointmentOrder, AppointmentOrderListFilter>
{
    public override List<AppointmentOrder> GetList(AppointmentOrderListFilter listFilter)
    {
        var list1 = base.FilterList(listFilter, Entities);
        var list2 = FilterList(listFilter, list1);
        return list2;
    }
    
    protected override List<AppointmentOrder> FilterList(AppointmentOrderListFilter listFilter,
        IList<AppointmentOrder> list)
    {
        IEnumerable<AppointmentOrder> result = list;
        if (!string.IsNullOrEmpty(listFilter.Position))
        {
            result = result.Where(x => x.Position.Contains(listFilter.Position));
        }

        if (listFilter.StartDate != null)
        {
            result = result.Where(
                x => x.EndDate == null || x.EndDate.Value >= listFilter.StartDate
            );
        }

        if (listFilter.EndDate != null)
        {
            result = result.Where(x => x.StartDate <= listFilter.EndDate);
        }

        return result.ToList();
    }
}