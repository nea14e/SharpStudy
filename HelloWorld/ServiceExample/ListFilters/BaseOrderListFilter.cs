namespace HelloWorld.ServiceExample.ListFilters;

public class BaseOrderListFilter
{
    public string? Number;
    
    public DateOnly? DateFrom;
    public DateOnly? DateTo;

    public string? EmployeeFio;

    public string? AuthorFio;
}