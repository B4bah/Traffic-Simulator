using System.Drawing;
using System.Windows.Forms;
using System.Linq;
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
        private readonly Button _restartBtn;
        private readonly Label _statusLabel;
        private readonly Label _stepLabel;

        public FormSimulation(Map map)
        {
            Text = "Traffic Simulator — Simulation";

            // Размер окна с учетом новых элементов управления
            Width = map.Width * CellSize + 100;
            Height = map.Height * CellSize + 200;

            _map = map;
            _controller = new SimulationController(_map);
            _controller.GameStatusChanged += OnGameStatusChanged;

            // Canvas для карты и машин
            _canvas = new Panel
            {
                Left = 20,
                Top = 120,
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

            // Статус игры
            _statusLabel = new Label
            {
                Text = "Статус: " + (_controller.Status == GameStatus.Running ? "Играется" : "Проигрыш"),
                Left = 20,
                Top = 20,
                Width = 200,
                Height = 25,
                Font = new Font("Arial", 12, FontStyle.Bold),
                ForeColor = _controller.Status == GameStatus.Running ? Color.Green : Color.Red
            };
            Controls.Add(_statusLabel);

            // Счетчик шагов
            _stepLabel = new Label
            {
                Text = "Шаг: 0",
                Left = 20,
                Top = 50,
                Width = 100,
                Height = 20
            };
            Controls.Add(_stepLabel);

            // Кнопка "Следующий ход"
            _nextStepBtn = new Button
            {
                Text = "Следующий ход",
                Left = 20,
                Top = 80,
                Width = 120,
                Height = 30
            };
            _nextStepBtn.Click += (_, _) =>
            {
                _controller.NextStep();
                _stepLabel.Text = $"Шаг: {_stepLabel.Text.Split(':')[1].Trim()}"; // Обновим в OnGameStatusChanged
                _canvas.Invalidate();
            };
            Controls.Add(_nextStepBtn);

            // Кнопка "Перезапуск"
            _restartBtn = new Button
            {
                Text = "Перезапуск",
                Left = 150,
                Top = 80,
                Width = 100,
                Height = 30
            };
            _restartBtn.Click += (_, _) =>
            {
                _controller.Restart();
                _canvas.Invalidate();
            };
            Controls.Add(_restartBtn);

            var editorBtn = new Button { Text = "В редактор", Left = 260, Top = 80, Width = 100, Height = 30 };
            editorBtn.Click += (_, _) =>
            {
                FormEditor editor = new FormEditor();
                editor.LoadMap(_map);  // ← Через публичный метод!
                editor.Show();
                this.Close();
            };
            Controls.Add(editorBtn);
        }

        private void OnGameStatusChanged()
        {
            // Обновляем интерфейс в основном потоке
            if (InvokeRequired)
            {
                Invoke(new MethodInvoker(() => UpdateUI()));
            }
            else
            {
                UpdateUI();
            }
        }

        private void UpdateUI()
        {
            _statusLabel.Text = "Статус: " + (_controller.Status == GameStatus.Running ? "Играется" : "Проигрыш");
            _statusLabel.ForeColor = _controller.Status == GameStatus.Running ? Color.Green : Color.Red;

            if (_controller.Status == GameStatus.GameOver)
            {
                _nextStepBtn.Enabled = false;
                MessageBox.Show("Проигрыш! Все точки входа заняты. Невозможно создать новые машины.",
                    "Игра окончена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                _nextStepBtn.Enabled = true;
            }
        }

        private void Canvas_Paint(object? sender, PaintEventArgs e)
        {
            DrawGrid(e.Graphics);
            DrawElements(e.Graphics);
            DrawCars(e.Graphics);
            DrawStatusOverlay(e.Graphics);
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
                        // Если EntryPoint свободен
                        if (!_controller.Cars.Any(c => c.CurrentCell == cell))
                        {
                            using var freeBrush = new SolidBrush(Color.FromArgb(100, Color.Lime));
                            g.FillRectangle(freeBrush, rect);
                        }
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
            PointF center = new(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
            float length = rect.Width * 0.25f;
            float headSize = rect.Width * 0.25f;
            PointF end = dir switch
            {
                Direction.Up => new(center.X, center.Y - length),
                Direction.Down => new(center.X, center.Y + length),
                Direction.Left => new(center.X - length, center.Y),
                Direction.Right => new(center.X + length, center.Y),
                _ => center
            };
            using Pen pen = new(Color.White, 2);
            g.DrawLine(pen, center, end);

            PointF[] arrowHead = dir switch
            {
                Direction.Up => new[]
                {
            new PointF(end.X, end.Y - headSize),
            new PointF(end.X - headSize / 2, end.Y),
            new PointF(end.X + headSize / 2, end.Y)
        },
                Direction.Down => new[]
                {
            new PointF(end.X, end.Y + headSize),
            new PointF(end.X - headSize / 2, end.Y),
            new PointF(end.X + headSize / 2, end.Y)
        },
                Direction.Left => new[]
                {
            new PointF(end.X - headSize, end.Y),
            new PointF(end.X, end.Y - headSize / 2),
            new PointF(end.X, end.Y + headSize / 2)
        },
                Direction.Right => new[]
                {
            new PointF(end.X + headSize, end.Y),
            new PointF(end.X, end.Y - headSize / 2),
            new PointF(end.X, end.Y + headSize / 2)
        },
                _ => Array.Empty<PointF>()
            };
            g.FillPolygon(Brushes.White, arrowHead);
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

        private void DrawStatusOverlay(Graphics g)
        {
            if (_controller.Status == GameStatus.GameOver)
            {
                // Полупрозрачный красный оверлей
                using var overlayBrush = new SolidBrush(Color.FromArgb(150, 255, 0, 0));
                g.FillRectangle(overlayBrush, 0, 0, _canvas.Width, _canvas.Height);

                // Текст "ПРОИГРЫШ"
                using var font = new Font("Arial", 48, FontStyle.Bold);
                var text = "ПРОИГРЫШ";
                var textSize = g.MeasureString(text, font);
                var x = (_canvas.Width - textSize.Width) / 2;
                var y = (_canvas.Height - textSize.Height) / 2;

                // Тень текста
                g.DrawString(text, font, Brushes.Black, x + 2, y + 2);
                g.DrawString(text, font, Brushes.White, x, y);
            }
        }

        private void Canvas_MouseClick(object? sender, MouseEventArgs e)
        {
            if (_controller.Status == GameStatus.GameOver)
                return;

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

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (_controller != null)
            {
                _controller.GameStatusChanged -= OnGameStatusChanged;
            }
        }
    }
}