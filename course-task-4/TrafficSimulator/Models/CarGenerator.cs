namespace TrafficSimulator.Models;

public class CarGenerator
{
    private readonly Map _map;

    public CarGenerator(Map map)
    {
        _map = map;
    }

    public List<Car> GenerateCars(IEnumerable<Car> existingCars)
    {
        var result = new List<Car>();

        foreach (var cell in _map.Cells)
        {
            if (cell.Element is EntryPoint)
            {
                bool occupied = existingCars.Any(c => c.CurrentCell == cell);

                if (!occupied)
                {
                    var car = new Car(cell, GetInitialDirection(cell));
                    result.Add(car);
                }
            }
        }

        return result;
    }

    public bool CanGenerateCar(IEnumerable<Car> existingCars)
    {
        foreach (var cell in _map.Cells)
        {
            if (cell.Element is EntryPoint)
            {
                bool occupied = existingCars.Any(c => c.CurrentCell == cell);

                if (!occupied)
                    return true;
            }
        }

        return false;
    }

    private Direction GetInitialDirection(Cell cell)
    {
        foreach (Direction direction in Enum.GetValues(typeof(Direction)))
        {
            var nextCell = GetCellInDirection(cell, direction);

            if (nextCell?.Element is RoadCell road && road.Direction == direction)
                return direction;
        }

        return Direction.Right;
    }

    private Cell? GetCellInDirection(Cell cell, Direction direction)
    {
        int x = cell.X;
        int y = cell.Y;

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