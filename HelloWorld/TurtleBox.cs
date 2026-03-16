namespace HelloWorld;

public class TurtleBox
{
    private readonly Turtle _turtle;

    public TurtleBox(Turtle turtle)
    {
        _turtle = turtle;
    }

    public Turtle Get()
    {
        return _turtle;
    }
}