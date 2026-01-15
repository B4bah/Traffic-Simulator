using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Model.Enums;
using System.Drawing;

namespace Model
{
    public class TrafficLight
    {
        // Текущая фаза - приватное поле
        private LightPhase _currentPhase = LightPhase.AllRed;

        // Только для чтения
        public LightPhase CurrentPhase => _currentPhase;

        /// <summary>Переключить на следующую фазу циклически</summary>
        public void SwitchState()
        {
            // Переход к следующей фазе по кругу
            _currentPhase = (LightPhase)(((int)_currentPhase + 1) % 3);
        }

        /// <summary>Разрешён ли манёвр?</summary>
        public bool IsMovementAllowed(Direction fromDirection, TurnDirection turn)
        {
            if (_currentPhase == LightPhase.AllRed)
                return false;

            // Определяем, к какой группе относится направление
            bool isNorthSouth = (fromDirection == Direction.Up || fromDirection == Direction.Down);

            if (_currentPhase == LightPhase.StraightRight_NS && isNorthSouth)
                return true; // Движение с С/Ю разрешено

            if (_currentPhase == LightPhase.StraightRight_WE && !isNorthSouth)
                return true; // Движение с З/В разрешено

            return false;
        }

        /// <summary>Отрисовка состояния светофора</summary>
        public void Draw(Graphics g, int screenX, int screenY, int cellSize)
        {
            int lightSize = cellSize / 4;
            int centerX = screenX + cellSize / 2;
            int centerY = screenY + cellSize / 2;

            // Красный круг - всегда
            g.FillEllipse(Brushes.Red, centerX - lightSize / 2, screenY + 2, lightSize, lightSize);

            // Зелёный круг - если есть разрешение
            if (_currentPhase != LightPhase.AllRed)
            {
                g.FillEllipse(Brushes.Green, centerX - lightSize / 2, screenY + lightSize + 4, lightSize, lightSize);
            }
        }
    }
}