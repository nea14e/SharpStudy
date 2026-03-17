namespace HelloWorld.ServiceExample.Entity;

/// <summary>
/// Базовый приказ
/// </summary>
public abstract class BaseOrder : BaseEntity
{
    public string Number;
    
    public DateOnly Date;

    public Person Employee;

    public Person Author;
}