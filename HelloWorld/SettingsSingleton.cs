namespace HelloWorld;

public class SettingsSingleton
{
    public Guid Id;

    private SettingsSingleton()
    {
        Id = Guid.NewGuid();
    }
    
    private static SettingsSingleton? _instance;

    public static SettingsSingleton GetInstance()
    {
        if (_instance == null)
        {
            _instance = new SettingsSingleton();
            Console.WriteLine($"SettingsSingleton: создаём " +
                              $"новый экземпляр (Id = {_instance.Id})");
        }
        else
        {
            Console.WriteLine($"SettingsSingleton: используем " +
                              $"ранее созданный экземпляр (Id = {_instance.Id})");
        }
        return _instance;
    }
}