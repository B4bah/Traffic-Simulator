// Models/ExitPoint.cs
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class ExitPoint : MapElement
    {
        // Конструктор без параметров
        public ExitPoint() : base()
        {
            Size = new Size(25, 25);
        }

        // Конструктор для удобства
        public ExitPoint(Point location) : base(location)
        {
            Size = new Size(25, 25);
        }

        public override string ToString()
        {
            return $"ExitPoint {Id} at {Location}";
        }
    }
}