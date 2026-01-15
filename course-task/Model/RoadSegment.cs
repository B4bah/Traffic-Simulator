using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model.Enums;
using System.Drawing;

namespace Model
{
    public class RoadSegment : MapElement
    {
        // Начальная и конечная точки
        private MapElement _start;
        private MapElement _end;

        // Направление движения от start к end
        private Direction _direction;

        // Занятость - критически важное поле
        private bool _isOccupied = false;
        private Car _occupyingCar = null;

        // Только для чтения
        public MapElement Start => _start;
        public MapElement End => _end;
        public Direction Direction => _direction;
        public bool IsOccupied => _isOccupied;

        public RoadSegment(MapElement start, MapElement end, Direction dir)
            : base((start.X + end.X) / 2, (start.Y + end.Y) / 2)
        {
            _start = start;
            _end = end;
            _direction = dir;
        }

        /// <summary>Попытаться занять сегмент машиной</summary>
        /// <returns>Успех операции</returns>
        public bool TryOccupy(Car car)
        {
            if (_isOccupied)
                return false;

            _isOccupied = true;
            _occupyingCar = car;
            return true;
        }

        /// <summary>Освободить сегмент</summary>
        public void Release()
        {
            _isOccupied = false;
            _occupyingCar = null;
        }

        /// <summary>Получить противоположный элемент</summary>
        public MapElement GetOtherEnd(MapElement from)
        {
            if (from == _start) return _end;
            if (from == _end) return _start;
            return null;
        }

        public override void Draw(Graphics g, int cellSize)
        {
            int startX = _start.X * cellSize + cellSize / 2;
            int startY = _start.Y * cellSize + cellSize / 2;
            int endX = _end.X * cellSize + cellSize / 2;
            int endY = _end.Y * cellSize + cellSize / 2;

            // Рисуем линию дороги
            var pen = _isOccupied ? Pens.Red : Pens.Black;
            g.DrawLine(pen, startX, startY, endX, endY);

            // Стрелка направления
            DrawArrow(g, startX, startY, endX, endY);
        }

        private void DrawArrow(Graphics g, int x1, int y1, int x2, int y2)
        {
            // Упрощённая стрелка - небольшой круг на конце
            int arrowSize = 4;
            g.FillEllipse(Brushes.Blue, x2 - arrowSize, y2 - arrowSize, arrowSize * 2, arrowSize * 2);
        }
    }
}