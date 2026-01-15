using System.Drawing;
using System.Windows.Forms;
using TrafficSimulator.Controllers;
using TrafficSimulator.Models;

namespace TrafficSimulator.Views
{
    public class FormSimulation : Form
    {
        private const int CellSize = 40;

        private readonly Map _map;
        private readonly SimulationController _controller;
        private readonly Panel _canvas;
        private readonly Button _nextStepBtn;

        public FormSimulation(Map map)
        {
            Text = "Traffic Simulator — Simulation";

            // Размер окна как в редакторе
            Width = map.Width * CellSize + 50;   // немного места под кнопки
            Height = map.Height * CellSize + 120;

            _map = map;
            _controller = new SimulationController(_map);

            // Canvas для карты и машин
            _canvas = new Panel
            {
                Left = 10,
                Top = 60,
                Width = map.Width * CellSize,
                Height = map.Height * CellSize,
                BackColor = Color.White
            };

            // Двойная буферизация для плавного рисования
            typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(_canvas, true, null);

            _canvas.Paint += Canvas_Paint;
            _canvas.MouseClick += Canvas_MouseClick;

            Controls.Add(_canvas);

            // Кнопка "Следующий ход"
            _nextStepBtn = new Button
            {
                Text = "Следующий ход",
                Left = 10,
                Top = 10,
                Width = 120
            };
            _nextStepBtn.Click += (_, _) =>
            {
                _controller.NextStep();
                _canvas.Invalidate();
            };
            Controls.Add(_nextStepBtn);
        }

        private void Canvas_Paint(object? sender, PaintEventArgs e)
        {
            DrawGrid(e.Graphics);
            DrawElements(e.Graphics);
            DrawCars(e.Graphics);
        }

        private void DrawGrid(Graphics g)
        {
            using var pen = new Pen(Color.LightGray);
            for (int x = 0; x <= _canvas.Width; x += CellSize)
                g.DrawLine(pen, x, 0, x, _canvas.Height);
            for (int y = 0; y <= _canvas.Height; y += CellSize)
                g.DrawLine(pen, 0, y, _canvas.Width, y);
        }

        private void DrawElements(Graphics g)
        {
            foreach (var cell in _map.Cells)
            {
                if (cell.Element == null) continue;

                Rectangle rect = new(cell.X * CellSize, cell.Y * CellSize, CellSize, CellSize);

                switch (cell.Element)
                {
                    case RoadCell road:
                        g.FillRectangle(Brushes.Black, rect);
                        DrawArrow(g, rect, road.Direction);
                        break;

                    case EntryPoint:
                        g.FillRectangle(Brushes.Green, rect);
                        break;

                    case ExitPoint:
                        g.FillRectangle(Brushes.Red, rect);
                        break;

                    case Crossroad cross:
                        Brush crossBrush = cross.TrafficLight.State == TrafficLightState.VerticalGreen
                            ? Brushes.LightBlue
                            : Brushes.Orange;
                        g.FillRectangle(crossBrush, rect);
                        break;
                }

                g.DrawRectangle(Pens.Black, rect);
            }
        }

        private void DrawCars(Graphics g)
        {
            foreach (var car in _controller.Cars)
            {
                Rectangle rect = new(car.X * CellSize + 6, car.Y * CellSize + 6, CellSize - 12, CellSize - 12);
                g.FillEllipse(Brushes.Yellow, rect);
                g.DrawEllipse(Pens.Black, rect);

                // Направление стрелкой
                DrawCarArrow(g, rect, car.Direction);
            }
        }

        private void DrawArrow(Graphics g, Rectangle rect, Direction dir)
        {
            Point center = new(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);

            Point end = dir switch
            {
                Direction.Up => new(center.X, rect.Top + 4),
                Direction.Down => new(center.X, rect.Bottom - 4),
                Direction.Left => new(rect.Left + 4, center.Y),
                Direction.Right => new(rect.Right - 4, center.Y),
                _ => center
            };

            using Pen pen = new Pen(Color.White, 2);
            g.DrawLine(pen, center, end);
        }

        private void DrawCarArrow(Graphics g, Rectangle rect, Direction dir)
        {
            Point center = new(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);

            Point end = dir switch
            {
                Direction.Up => new(center.X, rect.Top + 4),
                Direction.Down => new(center.X, rect.Bottom - 4),
                Direction.Left => new(rect.Left + 4, center.Y),
                Direction.Right => new(rect.Right - 4, center.Y),
                _ => center
            };

            using Pen pen = new Pen(Color.Red, 2);
            g.DrawLine(pen, center, end);
        }

        private void Canvas_MouseClick(object? sender, MouseEventArgs e)
        {
            int x = e.X / CellSize;
            int y = e.Y / CellSize;

            if (x < 0 || y < 0 || x >= _map.Width || y >= _map.Height)
                return;

            var cell = _map.GetCell(x, y);

            if (cell.Element is Crossroad cross)
            {
                cross.TrafficLight.Switch();
                _canvas.Invalidate();
            }
        }

    }
}
