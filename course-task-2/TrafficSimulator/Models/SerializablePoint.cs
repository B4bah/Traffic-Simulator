// Models/SerializablePoint.cs
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class SerializablePoint
    {
        [XmlAttribute("X")]
        public int X { get; set; }

        [XmlAttribute("Y")]
        public int Y { get; set; }

        public SerializablePoint() { }

        public SerializablePoint(Point point)
        {
            X = point.X;
            Y = point.Y;
        }

        public Point ToPoint() => new Point(X, Y);

        public override string ToString() => $"({X}, {Y})";
    }
}