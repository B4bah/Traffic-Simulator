namespace TrafficSimulator.Models;

public enum TrafficLightState
{
    VerticalGreen,
    HorizontalGreen
}

public class TrafficLight
{
    public TrafficLightState State { get; private set; } = TrafficLightState.VerticalGreen;

    public void Switch()
    {
        State = State == TrafficLightState.VerticalGreen
            ? TrafficLightState.HorizontalGreen
            : TrafficLightState.VerticalGreen;
    }
}
