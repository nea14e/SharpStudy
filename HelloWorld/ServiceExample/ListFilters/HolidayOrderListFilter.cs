namespace HelloWorld.ServiceExample.ListFilters;

public class HolidayOrderListFilter : BaseOrderListFilter
{
    public DateOnly? StartDate;
    public DateOnly? EndDate;
}