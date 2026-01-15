// Models/EntryPoint.cs
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class EntryPoint : MapElement
    {
        // Направление появления машин
        public enum Direction { Up, Right, Down, Left }

        [XmlAttribute("Direction")]
        public Direction EntryDirection { get; set; }

        // Конструктор без параметров
        public EntryPoint() : base()
        {
            Size = new Size(25, 25);
            EntryDirection = Direction.Right; // Направление по умолчанию
        }

        // Конструктор для удобства
        public EntryPoint(Point location, Direction direction = Direction.Right) : base(location)
        {
            EntryDirection = direction;
            Size = new Size(25, 25);
        }

        public override string ToString()
        {
            return $"EntryPoint {Id} at {Location}, Direction: {EntryDirection}";
        }
    }
}