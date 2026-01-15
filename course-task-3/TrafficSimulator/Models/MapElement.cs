namespace TrafficSimulator.Models;

public abstract class MapElement
{
    public int X { get; }
    public int Y { get; }

    protected MapElement(int x, int y)
    {
        X = x;
        Y = y;
    }
}
