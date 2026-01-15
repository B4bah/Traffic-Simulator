// Models/Map.cs
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Serialization;
using System.Linq; // для использования LINQ методов

namespace TrafficSimulator.Models
{
    [XmlRoot("Map")]
    public class Map
    {
        // Счетчик для генерации уникальных ID
        [XmlIgnore]
        private int _nextId = 1;

        [XmlArray("Crossroads")]
        [XmlArrayItem("Crossroad")]
        public List<Crossroad> Crossroads { get; set; } = new List<Crossroad>();

        [XmlArray("EntryPoints")]
        [XmlArrayItem("EntryPoint")]
        public List<EntryPoint> EntryPoints { get; set; } = new List<EntryPoint>();

        [XmlArray("ExitPoints")]
        [XmlArrayItem("ExitPoint")]
        public List<ExitPoint> ExitPoints { get; set; } = new List<ExitPoint>();

        [XmlArray("RoadSegments")]
        [XmlArrayItem("RoadSegment")]
        public List<RoadSegment> RoadSegments { get; set; } = new List<RoadSegment>();

        [XmlIgnore]
        public int Width { get; set; } = 800;

        [XmlIgnore]
        public int Height { get; set; } = 600;

        // Конструктор
        public Map() { }

        // Метод для генерации нового уникального ID
        public int GetNextId()
        {
            return _nextId++;
        }

        // Метод для добавления перекрестка с автоматическим ID
        public Crossroad AddCrossroad(Point location)
        {
            var crossroad = new Crossroad(location, GetNextId());
            Crossroads.Add(crossroad);
            return crossroad;
        }

        // Метод для добавления точки входа
        public EntryPoint AddEntryPoint(Point location, EntryPoint.Direction direction)
        {
            var entry = new EntryPoint(location, direction)
            {
                Id = GetNextId()
            };
            EntryPoints.Add(entry);
            return entry;
        }

        // Метод для добавления точки выхода
        public ExitPoint AddExitPoint(Point location)
        {
            var exit = new ExitPoint(location)
            {
                Id = GetNextId()
            };
            ExitPoints.Add(exit);
            return exit;
        }

        // Метод для восстановления ссылок после загрузки из файла
        public void RebuildReferences()
        {
            // Создаем словари для быстрого поиска по ID
            var elementsById = new Dictionary<int, MapElement>();

            if (Crossroads != null)
                foreach (var crossroad in Crossroads)
                    elementsById[crossroad.Id] = crossroad;

            if (EntryPoints != null)
                foreach (var entry in EntryPoints)
                    elementsById[entry.Id] = entry;

            if (ExitPoints != null)
                foreach (var exit in ExitPoints)
                    elementsById[exit.Id] = exit;

            // Восстанавливаем ссылки в RoadSegment
            if (RoadSegments != null)
            {
                foreach (var road in RoadSegments)
                {
                    if (elementsById.TryGetValue(road.StartElementId, out var startElement))
                        road.Start = startElement;

                    if (elementsById.TryGetValue(road.EndElementId, out var endElement))
                        road.End = endElement;
                }
            }

            // Обновляем счетчик ID
            _nextId = GetMaxId() + 1;
        }

        private int GetMaxId()
        {
            int maxId = 0;

            if (Crossroads != null)
                foreach (var crossroad in Crossroads)
                    if (crossroad.Id > maxId) maxId = crossroad.Id;

            if (EntryPoints != null)
                foreach (var entry in EntryPoints)
                    if (entry.Id > maxId) maxId = entry.Id;

            if (ExitPoints != null)
                foreach (var exit in ExitPoints)
                    if (exit.Id > maxId) maxId = exit.Id;

            return maxId;
        }
    }
}