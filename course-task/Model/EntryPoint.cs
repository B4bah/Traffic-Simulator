using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model.Enums;
using System.Drawing;

namespace Model
{
    public class EntryPoint : MapElement
    {
        private Direction _spawnDirection;
        private int _spawnInterval;
        private int _lastSpawnTick = -1000; // Отрицательное для первого спауна
        private RoadSegment _connectedRoad;

        public Direction SpawnDirection => _spawnDirection;
        public RoadSegment ConnectedRoad => _connectedRoad;

        public EntryPoint(int x, int y, Direction dir, int interval = 10)
            : base(x, y)
        {
            _spawnDirection = dir;
            _spawnInterval = interval;
        }

        public void ConnectRoad(RoadSegment road)
        {
            _connectedRoad = road;
        }

        /// <summary>Попытаться создать машину</summary>
        public Car TrySpawnCar(int currentTick, ExitPoint targetExit)
        {
            // Проверяем интервал
            if (currentTick - _lastSpawnTick < _spawnInterval)
                return null;

            // Проверяем, свободна ли дорога
            if (_connectedRoad == null || _connectedRoad.IsOccupied)
                return null;

            _lastSpawnTick = currentTick;
            return new Car(_connectedRoad, targetExit);
        }

        public override void Draw(Graphics g, int cellSize)
        {
            var rect = new Rectangle(X * cellSize, Y * cellSize, cellSize, cellSize);
            g.FillRectangle(Brushes.LightGreen, rect);
            g.DrawRectangle(Pens.DarkGreen, rect);

            // Буква "В" для входа
            var font = new Font("Arial", cellSize * 0.6f);
            g.DrawString("В", font, Brushes.DarkGreen,
                X * cellSize + 2, Y * cellSize + 2);
        }
    }
}
