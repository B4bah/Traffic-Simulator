namespace TrafficSimulator.Models;

public class RoadCell : MapElement
{
    public Direction Direction { get; }

    public RoadCell(int x, int y, Direction direction)
        : base(x, y)
    {
        Direction = direction;
    }
}
