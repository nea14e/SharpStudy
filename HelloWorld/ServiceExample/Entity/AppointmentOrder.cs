namespace HelloWorld.ServiceExample.Entity;

/// <summary>
/// Приказ о назначении
/// </summary>
public class AppointmentOrder : BaseOrder
{
    /// <summary>
    /// Должность
    /// </summary>
    public string Position;
    
    public DateOnly StartDate;
    
    public DateOnly? EndDate;
}