namespace HelloWorld.ServiceExample.CommonExtensions;

public static class ListExtensions
{
    public static int IndexOf<T>(this IList<T> list, Func<T, bool> condition)
    {
        var index = 0;
        foreach (var item in list)
        {
            if (condition(item))
            {
                return index;
            }

            index++;
        }

        return -1;
    }
}