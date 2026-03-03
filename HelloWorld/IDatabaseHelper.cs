namespace HelloWorld;

public interface IDatabaseHelper
{
    void CreateDatabase();
    
    void ExecuteNonQuery(string sql);
    
    List<List<object>> ExecuteQuery(string sql);
}