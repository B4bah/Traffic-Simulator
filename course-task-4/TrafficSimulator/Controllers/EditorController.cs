using TrafficSimulator.Models;

namespace TrafficSimulator.Controllers;

public enum EditorTool
{
    Road,
    Crossroad,
    Entry,
    Exit,
    TrafficLight
}

public class EditorController
{
    private Map _map;
    public Map Map => _map;

    public EditorTool CurrentTool { get; set; }

    private int? _roadStartX;
    private int? _roadStartY;

    public int? RoadStartX => _roadStartX;
    public int? RoadStartY => _roadStartY;

    public (int x, int y)? CurrentMousePos { get; set; }

    public EditorController(int width, int height)
    {
        _map = new Map(width, height);
    }

    public void ImportMap(Map newMap)
    {
        _map = newMap ?? throw new ArgumentNullException(nameof(newMap));
    }

    public void HandleClick(int x, int y)
    {
        if (CurrentTool == EditorTool.TrafficLight)
        {
            ToggleTrafficLight(x, y);
            return;
        }

        if (!_map.CanPlace(x, y))
            return;

        MapElement? element = CurrentTool switch
        {
            EditorTool.Crossroad => new Crossroad(x, y),
            EditorTool.Entry => new EntryPoint(x, y),
            EditorTool.Exit => new ExitPoint(x, y),
            _ => null
        };

        if (element != null)
        {
            _map.PlaceElement(element);
        }
    }

    public void HandleRightClick(int x, int y)
    {
        _map.RemoveElementAt(x, y);
    }

    public void ToggleTrafficLight(int x, int y)
    {
        var cell = _map.GetCell(x, y);

        if (cell.Element is Crossroad crossroad)
        {
            crossroad.TrafficLight.Switch();
        }
    }

    public void StartRoad(int x, int y)
    {
        _roadStartX = x;
        _roadStartY = y;
    }

    public void EndRoad(int x, int y)
    {
        if (_roadStartX == null || _roadStartY == null)
            return;

        int x0 = _roadStartX.Value;
        int y0 = _roadStartY.Value;
        int dx = x - x0;
        int dy = y - y0;

        bool horizontal = Math.Abs(dx) >= Math.Abs(dy);

        if (horizontal)
        {
            Direction direction = dx >= 0 ? Direction.Right : Direction.Left;
            int start = Math.Min(x0, x);
            int end = Math.Max(x0, x);

            for (int cx = start; cx <= end; cx++)
            {
                if (_map.CanPlace(cx, y0))
                    _map.PlaceElement(new RoadCell(cx, y0, direction));
            }
        }
        else
        {
            Direction direction = dy >= 0 ? Direction.Down : Direction.Up;
            int start = Math.Min(y0, y);
            int end = Math.Max(y0, y);

            for (int cy = start; cy <= end; cy++)
            {
                if (_map.CanPlace(x0, cy))
                    _map.PlaceElement(new RoadCell(x0, cy, direction));
            }
        }

        _roadStartX = null;
        _roadStartY = null;
    }

    public bool IsValidForSimulation()
    {
        var entries = _map.Cells.Where(c => c.Element is EntryPoint).ToList();
        var exits = _map.Cells.Where(c => c.Element is ExitPoint).ToList();

        if (!entries.Any() || !exits.Any())
            return false;

        foreach (var entryCell in entries)
        {
            var reachable = FindReachableCells(entryCell);

            if (reachable.Any(c => c.Element is ExitPoint))
                return true;
        }

        return false;
    }

    private HashSet<Cell> FindReachableCells(Cell start)
    {
        var visited = new HashSet<Cell>();
        var queue = new Queue<Cell>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Any())
        {
            var current = queue.Dequeue();

            foreach (var direction in Enum.GetValues(typeof(Direction)).Cast<Direction>())
            {
                var nextCell = GetCellInDirection(current, direction);

                if (nextCell != null && !visited.Contains(nextCell) &&
                    (nextCell.Element is RoadCell || nextCell.Element is Crossroad || nextCell.Element is ExitPoint))
                {
                    visited.Add(nextCell);
                    queue.Enqueue(nextCell);
                }
            }
        }

        return visited;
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

        return _map.GetCell(x, y);
    }
}