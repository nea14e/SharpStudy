namespace HelloWorld;

public class User
{
    public static DateTime MinBirthdate = new DateTime(1900, 1, 1);
    public static DateTime MaxBirthdate = new DateTime(2008, 1, 1);
    
    public string Login;
    public string Password;
    public DateTime Birthdate;
    public List<int>? Numbers;
}