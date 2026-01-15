// Models/MapElement.cs
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public abstract class MapElement
    {
        [XmlAttribute("Id")]
        public int Id { get; set; }

        [XmlIgnore]
        public Point Location { get; set; }

        [XmlIgnore]
        public Size Size { get; set; }

        [XmlElement("Location")]
        public SerializablePoint SerializableLocation
        {
            get => new SerializablePoint(Location);
            set => Location = value?.ToPoint() ?? Point.Empty;
        }

        [XmlElement("Size")]
        public SerializableSize SerializableSize
        {
            get => new SerializableSize(Size);
            set => Size = value?.ToSize() ?? Size.Empty;
        }

        // Базовый конструктор (без параметров)
        public MapElement()
        {
            Size = new Size(30, 30); // Размер по умолчанию
        }

        // Конструктор с параметрами
        public MapElement(Point location) : this()
        {
            Location = location;
        }
    }
}