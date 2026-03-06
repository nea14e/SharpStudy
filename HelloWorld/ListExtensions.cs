namespace HelloWorld;

public static class ListExtensions
{
    public static List<string> GetLongerList(this List<string> list, List<string> anotherList)
    {
        return list.Count >= anotherList.Count
            ? list
            : anotherList;
    }
}