using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Drawing;

namespace Model
{
    public class ExitPoint : MapElement
    {
        private RoadSegment _connectedRoad;

        public RoadSegment ConnectedRoad => _connectedRoad;

        public ExitPoint(int x, int y) : base(x, y) { }

        public void ConnectRoad(RoadSegment road)
        {
            _connectedRoad = road;
        }

        /// <summary>Проверить, достигла ли машина этого выхода</summary>
        public bool IsCarAtExit(Car car)
        {
            return car.CurrentSegment == _connectedRoad;
        }

        public override void Draw(Graphics g, int cellSize)
        {
            var rect = new Rectangle(X * cellSize, Y * cellSize, cellSize, cellSize);
            g.FillRectangle(Brushes.LightCoral, rect);
            g.DrawRectangle(Pens.DarkRed, rect);

            // Буква "В" для выхода (можно использовать другой символ)
            var font = new Font("Arial", cellSize * 0.6f);
            g.DrawString("В", font, Brushes.DarkRed,
                X * cellSize + 2, Y * cellSize + 2);
        }
    }
}