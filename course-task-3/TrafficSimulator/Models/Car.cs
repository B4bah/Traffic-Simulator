using TrafficSimulator.Models;

namespace TrafficSimulator.Models
{
    public class Car
    {
        public Cell CurrentCell { get; private set; }
        public Direction Direction { get; private set; }

        public int X => CurrentCell.X;
        public int Y => CurrentCell.Y;

        public Car(Cell startCell, Direction direction)
        {
            CurrentCell = startCell;
            Direction = direction;
        }

        public void MoveTo(Cell nextCell)
        {
            CurrentCell = nextCell;
        }

        public void ChangeDirection(Direction newDirection)
        {
            Direction = newDirection;
        }
    }
}
