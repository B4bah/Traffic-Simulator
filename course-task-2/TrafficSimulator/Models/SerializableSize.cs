// Models/SerializableSize.cs
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class SerializableSize
    {
        [XmlAttribute("Width")]
        public int Width { get; set; }

        [XmlAttribute("Height")]
        public int Height { get; set; }

        public SerializableSize() { }

        public SerializableSize(Size size)
        {
            Width = size.Width;
            Height = size.Height;
        }

        public Size ToSize() => new Size(Width, Height);

        public override string ToString() => $"{Width}x{Height}";
    }
}