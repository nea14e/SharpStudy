namespace HelloWorld.Trees;

public class Organization
{
    public int Id;
    
    public string Name;
    
    public int? ParentId;
    
    public List<Organization>? Childes;
}