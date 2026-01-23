using TrafficSimulator.Controllers;
using TrafficSimulator.Models;
using TrafficSimulator.Views;

namespace TrafficSimulator.Views;

// Панель с двойной буферизацией для плавной отрисовки
public class BufferedPanel : Panel
{
    public BufferedPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }
}

public class FormEditor : Form
{
    private const int CellSize = 40;

    private readonly EditorController _controller;
    private readonly BufferedPanel _canvas;

    // Для оптимизации MouseMove
    private (int x, int y)? _lastMouseCell = null;

    public FormEditor()
    {
        Text = "Traffic Simulator — Editor";
        Width = 1000;
        Height = 800;

        _controller = new EditorController(20, 15);

        _canvas = new BufferedPanel
        {
            Left = 10,
            Top = 60,
            Width = 800,
            Height = 600,
            BackColor = Color.White
        };

        _canvas.Paint += Canvas_Paint;
        _canvas.MouseClick += Canvas_MouseClick;
        _canvas.MouseDown += Canvas_MouseDown;
        _canvas.MouseUp += Canvas_MouseUp;
        _canvas.MouseMove += Canvas_MouseMove;

        Controls.Add(_canvas);

        // Кнопки инструментов
        Controls.Add(CreateButton("Дорога", 10, EditorTool.Road));
        Controls.Add(CreateButton("Перекрёсток", 110, EditorTool.Crossroad));
        Controls.Add(CreateButton("Вход", 260, EditorTool.Entry));
        Controls.Add(CreateButton("Выход", 360, EditorTool.Exit));
        Controls.Add(CreateSimulationButton("В симуляцию", 560));
    }

    public void LoadMap(Map map)
    {
        _controller.Map = map;
        _canvas.Invalidate();  // Перерисовка
    }

    private Button CreateButton(string text, int left, EditorTool tool)
    {
        var btn = new Button { Text = text, Left = left, Top = 10 };
        btn.Click += (_, _) => _controller.CurrentTool = tool;
        return btn;
    }

    private Button CreateSimulationButton(string text, int left)
    {
        var btn = new Button
        {
            Text = text,
            Left = left,
            Top = 10,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        btn.Click += (_, _) =>
        {
            if (!_controller.IsValidForSimulation())
            {
                MessageBox.Show(
                    "Карта недействительна для симуляции!\n" +
                    "Нужны: хотя бы 1 вход (зелёный), 1 выход (красный) И путь от входа к выходу по дорогам/перекрёсткам.",
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FormSimulation simForm = new FormSimulation(_controller.Map);
            simForm.Show();
            this.Hide();
        };
        return btn;
    }


    private void Canvas_MouseClick(object? sender, MouseEventArgs e)
    {
        int x = e.X / CellSize;
        int y = e.Y / CellSize;

        if (e.Button == MouseButtons.Right)
        {
            _controller.HandleRightClick(x, y);  // ← ПКМ ВСЕГДА удаляет
        }
        else if (e.Button == MouseButtons.Left)
        {
            if (_controller.CurrentTool != EditorTool.Road)
                _controller.HandleClick(x, y);  // ← ЛКМ только НЕ-дорогу
        }

        _canvas.Invalidate();
    }


    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        DrawGrid(e.Graphics);
        DrawElements(e.Graphics);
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
        foreach (var cell in _controller.Map.Cells)
        {
            if (cell.Element == null)
                continue;

            Rectangle rect = new(
                cell.X * CellSize,
                cell.Y * CellSize,
                CellSize,
                CellSize);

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

                case Crossroad c:
                    Brush crossBrush = c.TrafficLight.State == TrafficLightState.VerticalGreen
                        ? Brushes.LightBlue
                        : Brushes.Orange;

                    g.FillRectangle(crossBrush, rect);
                    break;
            }

            g.DrawRectangle(Pens.Black, rect);
        }

        // Временная "призрачная" дорога при перетаскивании
        if (_controller.CurrentTool == EditorTool.Road &&
            _controller.RoadStartX.HasValue && _controller.CurrentMousePos.HasValue)
        {
            int x0 = _controller.RoadStartX.Value;
            int y0 = _controller.RoadStartY.Value;
            int x1 = _controller.CurrentMousePos.Value.x;
            int y1 = _controller.CurrentMousePos.Value.y;

            bool horizontal = Math.Abs(x1 - x0) >= Math.Abs(y1 - y0);

            if (horizontal)
            {
                for (int cx = Math.Min(x0, x1); cx <= Math.Max(x0, x1); cx++)
                {
                    Rectangle rect = new(cx * CellSize, y0 * CellSize, CellSize, CellSize);
                    using Brush brush = new SolidBrush(Color.FromArgb(128, Color.Blue));
                    g.FillRectangle(brush, rect);
                }
            }
            else
            {
                for (int cy = Math.Min(y0, y1); cy <= Math.Max(y0, y1); cy++)
                {
                    Rectangle rect = new(x0 * CellSize, cy * CellSize, CellSize, CellSize);
                    using Brush brush = new SolidBrush(Color.FromArgb(128, Color.Blue));
                    g.FillRectangle(brush, rect);
                }
            }
        }
    }

    private void Canvas_MouseDown(object? sender, MouseEventArgs e)
    {
        if (_controller.CurrentTool != EditorTool.Road || e.Button != MouseButtons.Left)
            return;

        int x = e.X / CellSize;
        int y = e.Y / CellSize;

        _controller.StartRoad(x, y);
    }

    private void Canvas_MouseUp(object? sender, MouseEventArgs e)
    {
        if (_controller.CurrentTool != EditorTool.Road || e.Button != MouseButtons.Left)
            return;

        int x = e.X / CellSize;
        int y = e.Y / CellSize;

        _controller.EndRoad(x, y);
        _controller.CurrentMousePos = null;
        _lastMouseCell = null; // сброс для MouseMove
        _canvas.Invalidate();
    }

    private void Canvas_MouseMove(object? sender, MouseEventArgs e)
    {
        if (_controller.CurrentTool != EditorTool.Road || !_controller.RoadStartX.HasValue)
            return;

        int x = e.X / CellSize;
        int y = e.Y / CellSize;

        // Перерисовываем только при смене клетки
        if (_lastMouseCell.HasValue && _lastMouseCell.Value.x == x && _lastMouseCell.Value.y == y)
            return;

        _lastMouseCell = (x, y);
        _controller.CurrentMousePos = (x, y);
        _canvas.Invalidate();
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
}
