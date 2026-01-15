// Models/TrafficLight.cs
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class TrafficLight
    {
        // Состояние светофора
        public enum LightState { StraightOnly, RightOnly, AllStop }

        [XmlAttribute("State")]
        public LightState CurrentState { get; set; } = LightState.StraightOnly;

        // Конструктор
        public TrafficLight() { }

        // Метод для переключения состояния
        public void SwitchState()
        {
            // Циклическое переключение: Прямо -> Направо -> Стоп -> Прямо...
            CurrentState = (LightState)(((int)CurrentState + 1) % 3);
        }

        public override string ToString()
        {
            return $"TrafficLight: {CurrentState}";
        }
    }
}