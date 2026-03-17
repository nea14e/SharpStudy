namespace HelloWorld.ServiceExample.Entity;

public class Person : BaseEntity
{
    public string LastName;
    
    public string FirstName;
    
    public string? MiddleName;
    
    public DateOnly BirthDate;

    public override string ToString()
    {
        return $"{LastName} {FirstName} " + 
               (string.IsNullOrWhiteSpace(MiddleName) ? "" : $"{MiddleName} ") +
               $"({BirthDate})";
    }
}