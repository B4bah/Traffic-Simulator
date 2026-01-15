using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model.Enums;
using System.Drawing;

namespace Model
{
    public class Car
    {
        private static int _nextId = 1; // Статический счётчик

        private int _id;
        private RoadSegment _currentSegment;
        private ExitPoint _targetExit;
        private RoadSegment _plannedNextSegment; // План на следующий тик
        private Color _color;

        public int Id => _id;
        public RoadSegment CurrentSegment => _currentSegment;
        public ExitPoint TargetExit => _targetExit;
        public RoadSegment PlannedNextSegment => _plannedNextSegment;

        public Car(RoadSegment startSegment, ExitPoint targetExit)
        {
            _id = _nextId++;
            _currentSegment = startSegment;
            _targetExit = targetExit;
            _currentSegment.TryOccupy(this);

            // Случайный цвет для наглядности
            var rnd = new System.Random();
            _color = Color.FromArgb(rnd.Next(100, 256), rnd.Next(100, 256), rnd.Next(100, 256));
        }

        /// <summary>Рассчитать следующий шаг на основе текущей позиции</summary>
        public void CalculateNextStep(Map map)
        {
            _plannedNextSegment = null;

            // Если машина на сегменте дороги
            var nextElement = _currentSegment.GetOtherEnd(_currentSegment.Start);

            if (nextElement is Crossroad crossroad)
            {
                // На перекрёстке: нужно принять решение
                // Упрощённая логика: всегда едем к выходу по кратчайшему пути
                var direction = DetermineBestDirection(crossroad);
                _plannedNextSegment = crossroad.GetNextSegment(
                    _currentSegment.Direction,
                    direction);
            }
            else if (nextElement is ExitPoint)
            {
                // У выхода - машина скоро исчезнет
                _plannedNextSegment = null;
            }
            else
            {
                // На прямой дороге - продолжаем движение
                var nextRoad = map.GetNextStraightRoad(_currentSegment);
                _plannedNextSegment = nextRoad;
            }
        }

        /// <summary>Определить лучший поворот к цели</summary>
        private TurnDirection DetermineBestDirection(Crossroad atCrossroad)
        {
            // Упрощённая эвристика: смотрим, в каком направлении цель
            int dx = _targetExit.X - atCrossroad.X;
            int dy = _targetExit.Y - atCrossroad.Y;

            // Приоритет: прямо, если это ведёт к цели
            // Здесь нужна более сложная логика навигации
            return TurnDirection.Straight; // Заглушка
        }

        /// <summary>Выполнить запланированное перемещение</summary>
        public bool ExecuteMove()
        {
            if (_plannedNextSegment == null)
                return false;

            if (!_plannedNextSegment.TryOccupy(this))
                return false;

            _currentSegment.Release();
            _currentSegment = _plannedNextSegment;
            _plannedNextSegment = null;
            return true;
        }

        /// <summary>Отрисовка машины</summary>
        public void Draw(Graphics g, int cellSize)
        {
            if (_currentSegment == null) return;

            // Позиция в середине текущего сегмента
            int x = (_currentSegment.Start.X + _currentSegment.End.X) * cellSize / 2;
            int y = (_currentSegment.Start.Y + _currentSegment.End.Y) * cellSize / 2;

            var rect = new Rectangle(x - cellSize / 4, y - cellSize / 4, cellSize / 2, cellSize / 2);
            g.FillRectangle(new SolidBrush(_color), rect);
            g.DrawRectangle(Pens.Black, rect);

            // Номер машины
            var font = new Font("Arial", cellSize * 0.3f);
            g.DrawString(_id.ToString(), font, Brushes.White,
                x - cellSize / 4 + 2, y - cellSize / 4 + 2);
        }
    }
}