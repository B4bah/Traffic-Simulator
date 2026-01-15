using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace Model
{
    public abstract class MapElement
    {
        private int _x;
        private int _y;

        public int X => _x;
        public int Y => _y;

        protected MapElement(int x, int y)
        {
            _x = x;
            _y = y;
        }

        protected void SetPosition(int x, int y)
        {
            _x = x;
            _y = y;
        }

        public abstract void Draw(Graphics g, int cellSize);

        public virtual bool ContainsPoint(Point point, int cellSize)
        {
            // Было: new Rectangle(X, Y, cellSize, cellSize) - ОШИБКА
            // Нужно: new Rectangle(x, y, width, height)
            int screenX = X * cellSize;
            int screenY = Y * cellSize;
            var rect = new Rectangle(screenX, screenY, cellSize, cellSize);
            return rect.Contains(point);
        }
    }
}
