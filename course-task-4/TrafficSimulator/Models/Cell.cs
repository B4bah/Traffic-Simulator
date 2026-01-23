namespace TrafficSimulator.Models;

public class Cell
{
    public int X { get; }
    public int Y { get; }
    public MapElement? Element { get; internal set; }

    public Cell(int x, int y)
    {
        X = x;
        Y = y;
    }

    public bool IsFree => Element == null;
}