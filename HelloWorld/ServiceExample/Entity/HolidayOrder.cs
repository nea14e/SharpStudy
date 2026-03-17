namespace HelloWorld.ServiceExample.Entity;

/// <summary>
/// Приказ об отпуске
/// </summary>
public class HolidayOrder : BaseOrder
{
    public DateOnly StartDate;
    
    public DateOnly EndDate;
}