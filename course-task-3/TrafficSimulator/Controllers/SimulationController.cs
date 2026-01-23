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

        // Добавьте публичный метод (инкапсуляция OK)
        public Map ExportMap() => _map;

        public void NextStep()
        {
            if (Status == GameStatus.GameOver) return;
            _stepCount++;

            // 1. Генерация машин (каждые 2 тика)
            if (_stepCount % 2 == 0)
            {
                var newCars = _generator.GenerateCars(Cars);
                var entryPoints = _map.Cells.Where(c => c.Element is EntryPoint).ToList();
                if (entryPoints.Any() && newCars.Count == 0)
                {
                    Status = GameStatus.GameOver;
                    GameStatusChanged?.Invoke();
                    return;
                }
                Cars.AddRange(newCars);
            }

            // ФАЗА 1: Выезды с перекрёстков
            var crossroadMoves = new Dictionary<Car, Cell>();
            foreach (var car in Cars.ToList())
            {
                if (car.CurrentCell.Element is Crossroad cross)
                {
                    var next = GetNextCell(car);
                    if (next != null) crossroadMoves[car] = next;
                }
            }
            foreach (var pair in crossroadMoves)
                pair.Key.MoveTo(pair.Value);

            Cars.RemoveAll(c => c.CurrentCell.Element is ExitPoint);

            // ФАЗА 2: Остальные движения
            var normalMoves = new Dictionary<Car, Cell>();
            foreach (var car in Cars.ToList())
            {
                if (!(car.CurrentCell.Element is Crossroad))
                {
                    var next = GetNextCell(car);
                    if (next != null) normalMoves[car] = next;
                }
            }
            // Разрешение конфликтов: первая машина
            var filteredMoves = new Dictionary<Car, Cell>();
            foreach (var group in normalMoves.GroupBy(kv => kv.Value))
            {
                var winner = group.First();
                filteredMoves[winner.Key] = winner.Value;
            }
            foreach (var pair in filteredMoves)
                pair.Key.MoveTo(pair.Value);

            Cars.RemoveAll(c => c.CurrentCell.Element is ExitPoint);
        }

        // =========================
        // ЛОГИКА ДВИЖЕНИЯ
        // =========================

        private Cell? GetNextCell(Car car)
        {
            var current = car.CurrentCell;

            // ---- НА ПЕРЕКРЁСТКЕ (без изменений) ----
            if (current.Element is Crossroad cross)
            {
                var allowedDirs = cross.TrafficLight.State == TrafficLightState.VerticalGreen
                    ? new[] { Direction.Up, Direction.Down }
                    : new[] { Direction.Left, Direction.Right };
                var candidates = new[] { car.Direction, TurnRight(car.Direction) };
                foreach (var dir in candidates)
                {
                    if (!allowedDirs.Contains(dir)) continue;
                    var next = GetCellInDirection(current, dir);
                    if (next != null && IsCellFree(next))
                    {
                        car.ChangeDirection(dir);
                        return next;
                    }
                }
                return null;
            }

            // ---- ПЕРЕД ПЕРЕКРЁСТКОМ (НОВОЕ!) ----
            var straight = GetCellInDirection(current, car.Direction);
            if (straight == null) return null;

            if (straight.Element is Crossroad nextCross)
            {
                if (!IsCellFree(straight)) return null;

                // МОЖНО ЗАЕХАТЬ ПРИ ЛЮБОМ СВЕТЕ, если есть ВЫЕЗД по разрешению
                var allowedDirs = nextCross.TrafficLight.State == TrafficLightState.VerticalGreen
                    ? new[] { Direction.Up, Direction.Down }
                    : new[] { Direction.Left, Direction.Right };

                // Проверяем возможные выезды (прямо/направо)
                var candidates = new[] { car.Direction, TurnRight(car.Direction) };
                bool hasAllowedExit = candidates.Any(dir =>
                    allowedDirs.Contains(dir) &&
                    GetCellInDirection(straight, dir) is Cell outCell &&
                    IsCellFree(outCell)
                );

                if (hasAllowedExit) return straight;  // Заезжаем!
                return null;
            }

            // ---- ОБЫЧНАЯ ДОРОГА ----
            return IsCellFree(straight) ? straight : null;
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