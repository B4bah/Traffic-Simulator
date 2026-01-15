using Model.Enums;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Map
    {
        private int _width;
        private int _height;
        private List<MapElement> _elements;
        private List<Car> _cars;
        private CarGenerator _generator;
        private List<ExitPoint> _exitPoints;

        public int Width => _width;
        public int Height => _height;
        public IReadOnlyList<MapElement> Elements => _elements;
        public IReadOnlyList<Car> Cars => _cars;
        public CarGenerator Generator => _generator;

        public Map(int width, int height)
        {
            _width = width;
            _height = height;
            _elements = new List<MapElement>();
            _cars = new List<Car>();
            _exitPoints = new List<ExitPoint>();
            _generator = new CarGenerator(this);
        }

        /// <summary>Добавить элемент на карту</summary>
        public void AddElement(MapElement element)
        {
            _elements.Add(element);

            if (element is ExitPoint exit)
                _exitPoints.Add(exit);
        }

        /// <summary>Удалить элемент с карты</summary>
        public void RemoveElement(MapElement element)
        {
            _elements.Remove(element);

            if (element is ExitPoint exit)
                _exitPoints.Remove(exit);
        }

        /// <summary>Обработать один тик симуляции</summary>
        public void ProcessTimeTick(int currentTick)
        {
            // 1. Генерация новых машин
            var newCars = _generator.GenerateCars(currentTick, _exitPoints);
            _cars.AddRange(newCars);

            // 2. Расчёт следующих шагов для всех машин
            foreach (var car in _cars)
            {
                car.CalculateNextStep(this);
            }

            // 3. Проверка и разрешение конфликтов
            ResolveMovementConflicts();

            // 4. Применение перемещений
            ApplyCarMovements();

            // 5. Удаление машин, достигших выхода
            RemoveFinishedCars();
        }

        /// <summary>Найти элемент по координатам</summary>
        public MapElement GetElementAt(int x, int y)
        {
            return _elements.FirstOrDefault(e => e.X == x && e.Y == y);
        }

        /// <summary>Получить следующую прямую дорогу</summary>
        public RoadSegment GetNextStraightRoad(RoadSegment current)
        {
            // Упрощённая реализация - ищем сегмент в том же направлении
            var nextElement = current.GetOtherEnd(current.Start);

            if (nextElement is Crossroad crossroad)
            {
                // Запросим у перекрёстка движение прямо
                return crossroad.GetNextSegment(current.Direction, TurnDirection.Straight);
            }

            return null;
        }

        /// <summary>Проверка на блокировку всех входов (условие поражения)</summary>
        public bool AreAllEntriesBlocked()
        {
            var entries = _elements.OfType<EntryPoint>();
            return entries.All(e => e.ConnectedRoad?.IsOccupied == true);
        }

        /// <summary>Отрисовка всей карты</summary>
        public void Draw(Graphics g, int cellSize)
        {
            // Сначала дороги
            foreach (var element in _elements.OfType<RoadSegment>())
            {
                element.Draw(g, cellSize);
            }

            // Затем остальные элементы поверх
            foreach (var element in _elements.Where(e => !(e is RoadSegment)))
            {
                element.Draw(g, cellSize);
            }

            // Машины поверх всего
            foreach (var car in _cars)
            {
                car.Draw(g, cellSize);
            }
        }

        private void ResolveMovementConflicts()
        {
            // Словарь: сегмент -> список машин, желающих на него
            var segmentRequests = new Dictionary<RoadSegment, List<Car>>();

            foreach (var car in _cars)
            {
                if (car.PlannedNextSegment != null)
                {
                    if (!segmentRequests.ContainsKey(car.PlannedNextSegment))
                        segmentRequests[car.PlannedNextSegment] = new List<Car>();

                    segmentRequests[car.PlannedNextSegment].Add(car);
                }
            }

            // Отменяем движение, если на сегмент претендует больше 1 машины
            foreach (var kvp in segmentRequests)
            {
                if (kvp.Value.Count > 1)
                {
                    foreach (var car in kvp.Value)
                    {
                        // Отменяем план (можно добавить логику приоритетов)
                        var carType = car.GetType();
                        var plannedField = carType.GetField("_plannedNextSegment",
                            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        plannedField?.SetValue(car, null);
                    }
                }
            }
        }

        private void ApplyCarMovements()
        {
            foreach (var car in _cars.ToList()) // Копия для безопасного удаления
            {
                car.ExecuteMove();
            }
        }

        private void RemoveFinishedCars()
        {
            for (int i = _cars.Count - 1; i >= 0; i--)
            {
                var car = _cars[i];

                // Если машина на сегменте выхода
                if (car.CurrentSegment?.End is ExitPoint exit &&
                    exit.IsCarAtExit(car))
                {
                    car.CurrentSegment.Release();
                    _cars.RemoveAt(i);
                }
            }
        }
    }
}