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
    public Map Map { get; set; }
    public EditorTool CurrentTool { get; set; }

    private int? _roadStartX;
    private int? _roadStartY;

    public int? RoadStartX => _roadStartX;
    public int? RoadStartY => _roadStartY;


    // Текущая позиция мыши для предпросмотра дороги
    public (int x, int y)? CurrentMousePos { get; set; }



    public EditorController(int width, int height)
    {
        Map = new Map(width, height);
    }

    // Метод импорта (инкапсуляция OK)
    public void ImportMap(Map newMap)
    {
        Map = newMap;  // Внутри класса — нормально
    }


    public void HandleClick(int x, int y)
    {
        if (CurrentTool == EditorTool.TrafficLight)
        {
            ToggleTrafficLight(x, y);
            return;
        }

        if (!Map.CanPlace(x, y))
            return;

        MapElement element = CurrentTool switch
        {
            EditorTool.Crossroad => new Crossroad(x, y),
            EditorTool.Entry => new EntryPoint(x, y),
            EditorTool.Exit => new ExitPoint(x, y),
            _ => null
        };

        if (element != null)
        {
            Map.PlaceElement(element);
        }


        Map.PlaceElement(element);
    }


    public void HandleRightClick(int x, int y)
    {
        Map.RemoveElementAt(x, y);
    }

    public void ToggleTrafficLight(int x, int y)
    {
        var cell = Map.GetCell(x, y);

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
            Direction dir = dx >= 0 ? Direction.Right : Direction.Left;
            int start = Math.Min(x0, x);
            int end = Math.Max(x0, x);

            for (int cx = start; cx <= end; cx++)
            {
                if (Map.CanPlace(cx, y0))
                    Map.PlaceElement(new RoadCell(cx, y0, dir));
            }
        }
        else
        {
            Direction dir = dy >= 0 ? Direction.Down : Direction.Up;
            int start = Math.Min(y0, y);
            int end = Math.Max(y0, y);

            for (int cy = start; cy <= end; cy++)
            {
                if (Map.CanPlace(x0, cy))
                    Map.PlaceElement(new RoadCell(x0, cy, dir));
            }
        }

        _roadStartX = null;
        _roadStartY = null;
    }

    public bool IsValidForSimulation()
    {
        // 1. Есть ли входы/выходы?
        var entries = Map.Cells.Where(c => c.Element is EntryPoint).ToList();
        var exits = Map.Cells.Where(c => c.Element is ExitPoint).ToList();
        if (!entries.Any() || !exits.Any())
            return false;

        // 2. Есть ли путь от хотя бы одного входа к выходу?
        foreach (var entryCell in entries)
        {
            var reachable = FindReachableCells(entryCell);
            if (reachable.Any(c => c.Element is ExitPoint))
                return true;  // Нашёлся путь!
        }
        return false;
    }

    // BFS для поиска достижимых клеток (дороги → cross → дороги)
    private HashSet<Cell> FindReachableCells(Cell start)
    {
        var visited = new HashSet<Cell>();
        var queue = new Queue<Cell>();
        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Any())
        {
            var current = queue.Dequeue();
            foreach (var dir in Enum.GetValues<Direction>())
            {
                var next = GetCellInDirection(current, dir);
                if (next != null && !visited.Contains(next) &&
                    (next.Element is RoadCell || next.Element is Crossroad || next.Element is ExitPoint))
                {
                    visited.Add(next);
                    queue.Enqueue(next);
                }
            }
        }
        return visited;
    }

    private Cell? GetCellInDirection(Cell from, Direction dir)
    {
        int x = from.X, y = from.Y;
        switch (dir)
        {
            case Direction.Up: y--; break;
            case Direction.Down: y++; break;
            case Direction.Left: x--; break;
            case Direction.Right: x++; break;
        }
        if (x < 0 || y < 0 || x >= Map.Width || y >= Map.Height) return null;
        return Map.GetCell(x, y);
    }

}
