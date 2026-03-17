namespace HelloWorld.ServiceExample.Entity;

/// <summary>
/// Больничный
/// </summary>
public class DisabilitySheet : BaseEntity
{
    public Person Employee;
    
    public DateOnly StartDate;

    public DateOnly? EndDate;
}