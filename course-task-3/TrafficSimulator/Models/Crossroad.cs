namespace TrafficSimulator.Models;

public class Crossroad : MapElement
{
    public TrafficLight TrafficLight { get; } = new TrafficLight();

    public Crossroad(int x, int y) : base(x, y) { }
}
