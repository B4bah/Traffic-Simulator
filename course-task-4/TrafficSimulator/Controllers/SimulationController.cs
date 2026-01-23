using TrafficSimulator.Models;

namespace TrafficSimulator.Controllers;

public class SimulationController
{
    private readonly Map _map;
    private readonly CarGenerator _carGenerator;
    private readonly List<Car> _cars = new();
    private int _stepCount = 0;

    public IReadOnlyList<Car> Cars => _cars;
    public GameStatus Status { get; private set; } = GameStatus.Running;
    public event Action? GameStatusChanged;

    public SimulationController(Map map)
    {
        _map = map;
        _carGenerator = new CarGenerator(map);
    }

    public Map ExportMap() => _map;

    public void NextStep()
    {
        if (Status == GameStatus.GameOver)
            return;

        _stepCount++;

        // 1. Генерация машин (каждые 2 тика)
        if (_stepCount % 2 == 0)
        {
            var newCars = _carGenerator.GenerateCars(_cars);
            var entryPoints = _map.Cells.Where(c => c.Element is EntryPoint).ToList();

            if (entryPoints.Any() && newCars.Count == 0)
            {
                Status = GameStatus.GameOver;
                GameStatusChanged?.Invoke();
                return;
            }

            _cars.AddRange(newCars);
        }

        // ФАЗА 1: Выезды с перекрёстков
        var crossroadMoves = new Dictionary<Car, Cell>();

        foreach (var car in _cars.ToList())
        {
            if (car.CurrentCell.Element is Crossroad cross)
            {
                var nextCell = GetNextCell(car);
                if (nextCell != null)
                    crossroadMoves[car] = nextCell;
            }
        }

        foreach (var pair in crossroadMoves)
            pair.Key.MoveTo(pair.Value);

        _cars.RemoveAll(c => c.CurrentCell.Element is ExitPoint);

        // ФАЗА 2: Остальные движения
        var normalMoves = new Dictionary<Car, Cell>();

        foreach (var car in _cars.ToList())
        {
            if (!(car.CurrentCell.Element is Crossroad))
            {
                var nextCell = GetNextCell(car);
                if (nextCell != null)
                    normalMoves[car] = nextCell;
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

        _cars.RemoveAll(c => c.CurrentCell.Element is ExitPoint);
    }

    private Cell? GetNextCell(Car car)
    {
        var current = car.CurrentCell;

        // ---- НА ПЕРЕКРЁСТКЕ (без изменений) ----
        if (current.Element is Crossroad cross)
        {
            var allowedDirections = cross.TrafficLight.State == TrafficLightState.VerticalGreen
                ? new[] { Direction.Up, Direction.Down }
                : new[] { Direction.Left, Direction.Right };

            var candidates = new[] { car.Direction, TurnRight(car.Direction) };

            foreach (var direction in candidates)
            {
                if (!allowedDirections.Contains(direction))
                    continue;

                var nextCell = GetCellInDirection(current, direction);

                if (nextCell != null && IsCellFree(nextCell))
                {
                    car.ChangeDirection(direction);
                    return nextCell;
                }
            }

            return null;
        }

        // ---- ПЕРЕД ПЕРЕКРЁСТКОМ (НОВОЕ!) ----
        var straight = GetCellInDirection(current, car.Direction);

        if (straight == null)
            return null;

        if (straight.Element is Crossroad nextCross)
        {
            if (!IsCellFree(straight))
                return null;

            // МОЖНО ЗАЕХАТЬ ПРИ ЛЮБОМ СВЕТЕ, если есть ВЫЕЗД по разрешению
            var allowedDirections = nextCross.TrafficLight.State == TrafficLightState.VerticalGreen
                ? new[] { Direction.Up, Direction.Down }
                : new[] { Direction.Left, Direction.Right };

            // Проверяем возможные выезды (прямо/направо)
            var candidates = new[] { car.Direction, TurnRight(car.Direction) };

            bool hasAllowedExit = candidates.Any(direction =>
                allowedDirections.Contains(direction) &&
                GetCellInDirection(straight, direction) is Cell outCell &&
                IsCellFree(outCell)
            );

            if (hasAllowedExit)
                return straight; // Заезжаем!

            return null;
        }

        // ---- ОБЫЧНАЯ ДОРОГА ----
        return IsCellFree(straight) ? straight : null;
    }

    private Cell? GetCellInDirection(Cell from, Direction direction)
    {
        int x = from.X;
        int y = from.Y;

        switch (direction)
        {
            case Direction.Up:
                y--;
                break;
            case Direction.Down:
                y++;
                break;
            case Direction.Left:
                x--;
                break;
            case Direction.Right:
                x++;
                break;
        }

        if (x < 0 || y < 0 || x >= _map.Width || y >= _map.Height)
            return null;

        var cell = _map.GetCell(x, y);

        // Можно ехать только:
        // - по дороге с тем же направлением
        // - в перекрёсток
        // - в выход
        if (cell.Element is RoadCell road && road.Direction == direction)
            return cell;

        if (cell.Element is Crossroad || cell.Element is ExitPoint)
            return cell;

        return null;
    }

    private bool IsCellFree(Cell cell)
    {
        return _cars.All(c => c.CurrentCell != cell);
    }

    private Direction TurnRight(Direction direction) => direction switch
    {
        Direction.Up => Direction.Right,
        Direction.Right => Direction.Down,
        Direction.Down => Direction.Left,
        Direction.Left => Direction.Up,
        _ => direction
    };

    public void Restart()
    {
        Status = GameStatus.Running;
        _stepCount = 0;
        _cars.Clear();
        GameStatusChanged?.Invoke();
    }
}