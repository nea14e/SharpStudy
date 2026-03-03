namespace HelloWorld;

public class PostgresHelper : IDatabaseHelper
{
    public void CreateDatabase()
    {
        Console.WriteLine("Creating Postgres database");
    }

    public void ExecuteNonQuery(string sql)
    {
        Console.WriteLine($"Executing {sql} in Postgres");
    }

    public List<List<object>> ExecuteQuery(string sql)
    {
        var result = $"Executing {sql} in Postgres";
        Console.WriteLine(result);
        return [[result]];
    }
}