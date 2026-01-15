using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model.Enums;
using System.Drawing;

namespace Model
{
    public class Crossroad
    {
        private TrafficLight _trafficLight;

        private RoadSegment[] _connectedSegments;

        public TrafficLight TrafficLight => _trafficLight;

        public Crossroad(int x, int y) : base(x, y)
        {
            _trafficLight = new TrafficLight();
            _connectedSegments = new RoadSegment[4];
        }

        public void ConnectedSegment(RoadSegment segment, Direction fromDirection)
        {
            _connectedSegments[(int)fromDirection] = segment;
        }

        public RoadSegment GetNextSegment(Direction fromDirection, TurnDirection turn)
        {
            if (!_trafficLight.IsMovementAllowed(fromDirection, turn))
                return null;

            Direction newDirection = CalculateNewDirection(fromDirection, turn);

            return _connectedSegments[(int)newDirection];
        }

        private Direction CalculateNewDirection(Direction from, TurnDirection turn)
        {
            int directionValue = (int)from;

            switch (turn)
            {
                case TurnDirection.Straight:
                    return from;

                case TurnDirection.Right:
                    return (Direction)((directionValue + 1) % 4);

                default:
                    return from;
            }
        }

        public override void Draw(Graphics g, int cellSize)
        {
            var rect = new Rectangle(X * cellSize, Y * cellSize, cellSize);
            g.FillRectangle(Brushes.LightGray, rect);
            g.DrawRectangle(Pens.Black, rect);

            _trafficLight.Draw(g, X * cellSize, Y * cellSize, cellSize);
        }
    }
}
