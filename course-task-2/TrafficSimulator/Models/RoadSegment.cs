// Models/RoadSegment.cs
using System;
using System.Drawing;
using System.Xml.Serialization;

namespace TrafficSimulator.Models
{
    public class RoadSegment
    {
        // Вместо прямого хранения объектов, храним их ID
        [XmlAttribute("StartId")]
        public int StartElementId { get; set; }

        [XmlAttribute("EndId")]
        public int EndElementId { get; set; }

        // Ссылки на реальные объекты (не сериализуются)
        [XmlIgnore]
        public MapElement Start { get; set; }

        [XmlIgnore]
        public MapElement End { get; set; }

        // Конструктор без параметров (для сериализации)
        public RoadSegment() { }

        // Конструктор для удобства
        public RoadSegment(MapElement start, MapElement end)
        {
            Start = start;
            End = end;

            // Получаем ID элементов
            if (start != null) StartElementId = start.Id;
            if (end != null) EndElementId = end.Id;
        }

        public override string ToString()
        {
            return $"Road from element {StartElementId} to {EndElementId}";
        }
    }
}