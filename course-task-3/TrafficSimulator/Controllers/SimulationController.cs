using TrafficSimulator.Models;

namespace TrafficSimulator.Controllers
{
    public class SimulationController
    {
        private readonly Map _map;
        private readonly CarGenerator _generator;
        private int _stepCount = 0;

        public List<Car> Cars { get; } = new();
        public GameStatus Status { get; private set; } = GameStatus.Running;
        public event Action? GameStatusChanged;

        public SimulationController(Map map)
        {
            _map = map;
            _generator = new CarGenerator(map);
        }

        public void NextStep()
        {
            if (Status == GameStatus.GameOver)
                return;

            _stepCount++;

            // 1. Генерация машин (каждый второй тик)
            if (_stepCount % 2 == 0)
            {
                var newCars = _generator.GenerateCars(Cars);

                // Проверяем возможность генерации новых машин
                var entryPoints = _map.Cells.Where(c => c.Element is EntryPoint).ToList();
                var occupiedEntryPoints = Cars.Where(c => c.CurrentCell.Element is EntryPoint)
                                              .Select(c => c.CurrentCell)
                                              .ToList();

                // Если есть EntryPoint, но ни одной машины не было сгенерировано
                // (все EntryPoint заняты)
                if (entryPoints.Any() && newCars.Count == 0)
                {
                    Status = GameStatus.GameOver;
                    GameStatusChanged?.Invoke();
                    return;
                }

                Cars.AddRange(newCars);
            }

            // 2. Рассчитываем перемещения
            var moves = new Dictionary<Car, Cell>();

            foreach (var car in Cars)
            {
                var next = GetNextCell(car);
                if (next != null)
                    moves[car] = next;
            }

            // 3. Применяем перемещения
            foreach (var pair in moves)
            {
                var car = pair.Key;
                var nextCell = pair.Value;

                car.MoveTo(nextCell);
            }

            // 4. Удаляем машины на выходах
            Cars.RemoveAll(c => c.CurrentCell.Element is ExitPoint);
        }

        // =========================
        // ЛОГИКА ДВИЖЕНИЯ
        // =========================

        private Cell? GetNextCell(Car car)
        {
            var current = car.CurrentCell;

            // ---- ПЕРЕКРЁСТОК ----
            if (current.Element is Crossroad cross)
            {
                var allowedDirs = cross.TrafficLight.State == TrafficLightState.VerticalGreen
                    ? new[] { Direction.Up, Direction.Down }
                    : new[] { Direction.Left, Direction.Right };

                // Сначала прямо, потом направо
                var candidates = new[]
                {
                    car.Direction,
                    TurnRight(car.Direction)
                };

                foreach (var dir in candidates)
                {
                    if (!allowedDirs.Contains(dir))
                        continue;

                    var next = GetCellInDirection(current, dir);
                    if (next != null && IsCellFree(next))
                    {
                        car.ChangeDirection(dir);
                        return next;
                    }
                }

                return null; // ждём
            }

            // ---- ОБЫЧНАЯ ДОРОГА ----
            var straight = GetCellInDirection(current, car.Direction);
            if (straight != null && IsCellFree(straight))
                return straight;

            return null;
        }

        // =========================
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // =========================

        private Cell? GetCellInDirection(Cell from, Direction dir)
        {
            int x = from.X;
            int y = from.Y;

            switch (dir)
            {
                case Direction.Up: y--; break;
                case Direction.Down: y++; break;
                case Direction.Left: x--; break;
                case Direction.Right: x++; break;
            }

            if (x < 0 || y < 0 || x >= _map.Width || y >= _map.Height)
                return null;

            var cell = _map.GetCell(x, y);

            // Можно ехать только:
            // - по дороге с тем же направлением
            // - в перекрёсток
            // - в выход
            if (cell.Element is RoadCell road && road.Direction == dir)
                return cell;

            if (cell.Element is Crossroad || cell.Element is ExitPoint)
                return cell;

            return null;
        }

        private bool IsCellFree(Cell cell)
        {
            return Cars.All(c => c.CurrentCell != cell);
        }

        private Direction TurnRight(Direction dir) => dir switch
        {
            Direction.Up => Direction.Right,
            Direction.Right => Direction.Down,
            Direction.Down => Direction.Left,
            Direction.Left => Direction.Up,
            _ => dir
        };

        public void Restart()
        {
            Status = GameStatus.Running;
            _stepCount = 0;
            Cars.Clear();
            GameStatusChanged?.Invoke();
        }
    }
}