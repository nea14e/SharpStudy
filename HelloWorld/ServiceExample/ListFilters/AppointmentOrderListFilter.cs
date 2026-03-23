namespace HelloWorld.ServiceExample.ListFilters;

public class AppointmentOrderListFilter : BaseOrderListFilter
{
    /// <summary>
    /// Должность
    /// </summary>
    public string? Position;
    
    public DateOnly? StartDate;
    public DateOnly? EndDate;
}