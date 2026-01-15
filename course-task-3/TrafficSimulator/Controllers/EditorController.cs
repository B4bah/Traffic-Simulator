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
    public Map Map { get; }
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

}
