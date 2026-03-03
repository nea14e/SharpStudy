namespace HelloWorld;

public class MsSqlHelper : IDatabaseHelper
{
    public void CreateDatabase()
    {
        Console.WriteLine("Creating MS SQL database");
    }

    public void ExecuteNonQuery(string sql)
    {
        Console.WriteLine($"Executing {sql} in MS SQL");
    }

    public List<List<object>> ExecuteQuery(string sql)
    {
        var result = $"Executing {sql} in MS SQL";
        Console.WriteLine(result);
        return [[result]];
    }
}