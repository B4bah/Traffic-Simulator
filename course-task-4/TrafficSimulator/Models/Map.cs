using TrafficSimulator.Models;

public class Map
{
    public int Width { get; }
    public int Height { get; }
    private readonly Cell[,] _cells;

    public Map(int width, int height)
    {
        Width = width;
        Height = height;
        _cells = new Cell[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                _cells[x, y] = new Cell(x, y);
            }
        }
    }

    public Cell GetCell(int x, int y) => _cells[x, y];

    public bool CanPlace(int x, int y) =>
        x >= 0 && y >= 0 && x < Width && y < Height && _cells[x, y].IsFree;

    public void PlaceElement(MapElement element)
    {
        _cells[element.X, element.Y].Element = element;
    }

    public IEnumerable<Cell> Cells
    {
        get
        {
            foreach (var cell in _cells)
            {
                yield return cell;
            }
        }
    }

    public void RemoveElementAt(int x, int y)
    {
        if (x < 0 || y < 0 || x >= Width || y >= Height)
            return;

        _cells[x, y].Element = null;
    }
}