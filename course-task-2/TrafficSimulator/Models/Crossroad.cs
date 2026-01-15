// Models/Crossroad.cs
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class Crossroad : MapElement
    {
        // Светофор этого перекрестка
        [XmlElement("TrafficLight")]
        public TrafficLight TrafficLight { get; set; }

        // Конструктор без параметров для сериализации
        public Crossroad() : base()
        {
            TrafficLight = new TrafficLight();
        }

        // Конструктор с координатами
        public Crossroad(Point location) : base(location)
        {
            TrafficLight = new TrafficLight();
        }

        // Конструктор с координатами и ID
        public Crossroad(Point location, int id) : base(location)
        {
            Id = id;
            TrafficLight = new TrafficLight();
        }

        public override string ToString()
        {
            return $"Crossroad {Id} at {Location}";
        }
    }
}