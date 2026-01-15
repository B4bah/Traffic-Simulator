//using System.Linq;
//using TrafficSimulator.Models.Simulation;

//namespace TrafficSimulator.Models
//{
//    public class CarGenerator
//    {
//        private Map _map;
//        private Random _random = new Random();
//        private float _timeSinceLastCar = 0;
//        private float _spawnInterval = 3.0f; // секунды

//        public System.Collections.Generic.List<Car> Cars { get; private set; }

//        public CarGenerator(Map map)
//        {
//            _map = map;
//            Cars = new System.Collections.Generic.List<Car>();
//        }

//        public void Update(float deltaTime)
//        {
//            _timeSinceLastCar += deltaTime;

//            if (_timeSinceLastCar >= _spawnInterval)
//            {
//                TrySpawnCar();
//                _timeSinceLastCar = 0;
//            }

//            // Обновляем все машины
//            foreach (var car in Cars)
//            {
//                car.Update(deltaTime);
//            }

//            // Удаляем машины, которые достигли выхода
//            Cars.RemoveAll(car => car.CurrentRoadIndex >= car.Route.Count);
//        }

//        private void TrySpawnCar()
//        {
//            if (_map.EntryPoints.Count == 0 || _map.ExitPoints.Count == 0) return;

//            // Выбираем случайный вход и выход
//            var entry = _map.EntryPoints[_random.Next(_map.EntryPoints.Count)];
//            var exit = _map.ExitPoints[_random.Next(_map.ExitPoints.Count)];

//            // Создаем машину
//            var car = new Car(entry.SpawnPoint, exit);

//            // Находим маршрут (пока простой: первая попавшаяся дорога от входа и затем случайные дороги к выходу)
//            // Это временная реализация, позже нужно улучшить.
//            var startRoads = _map.RoadSegments.Where(r => r.Start == entry).ToList();
//            if (startRoads.Count == 0) return;

//            car.Route.Add(startRoads[0]);
//            // Здесь должен быть алгоритм поиска пути, но пока просто добавляем одну дорогу
//            // Для тестирования можно добавить несколько дорог вручную, если они есть.

//            Cars.Add(car);
//        }

//        public void Draw(Graphics g)
//        {
//            foreach (var car in Cars)
//            {
//                RectangleF rect = new RectangleF(car.Position.X - 5, car.Position.Y - 5, 10, 10);
//                using (Brush brush = new SolidBrush(car.Color))
//                {
//                    g.FillEllipse(brush, rect);
//                }
//                g.DrawEllipse(Pens.Black, rect.X, rect.Y, rect.Width, rect.Height);
//            }
//        }
//    }
//}