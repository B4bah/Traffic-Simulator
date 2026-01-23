using System.Drawing;
using System.Windows.Forms;

using TrafficSimulator.Controllers;
using TrafficSimulator.Models;

namespace TrafficSimulator.Views;

public class FormEditor : Form
{
    private const int CellSize = 40;

    private EditorController _controller;
    private BufferedPanel _canvas;
    private (int x, int y)? _lastMouseCell = null;

    public FormEditor()
    {
        InitializeForm();
        InitializeController();
        InitializeCanvas();
        InitializeButtons();
        BindEvents();
    }

    private void InitializeForm()
    {
        Text = "Traffic Simulator — Editor";
        Width = 1000;
        Height = 800;
    }

    private void InitializeController()
    {
        _controller = new EditorController(20, 15);
    }

    private void InitializeCanvas()
    {
        _canvas = new BufferedPanel
        {
            Left = 10,
            Top = 60,
            Width = 800,
            Height = 600,
            BackColor = Color.White
        };

        Controls.Add(_canvas);
    }

    private void InitializeButtons()
    {
        Controls.Add(CreateToolButton("Дорога", 10, EditorTool.Road));
        Controls.Add(CreateToolButton("Перекрёсток", 110, EditorTool.Crossroad));
        Controls.Add(CreateToolButton("Вход", 260, EditorTool.Entry));
        Controls.Add(CreateToolButton("Выход", 360, EditorTool.Exit));
        Controls.Add(CreateSimulationButton("В симуляцию", 560));
    }

    private void BindEvents()
    {
        _canvas.Paint += Canvas_Paint;
        _canvas.MouseClick += Canvas_MouseClick;
        _canvas.MouseDown += Canvas_MouseDown;
        _canvas.MouseUp += Canvas_MouseUp;
        _canvas.MouseMove += Canvas_MouseMove;
    }

    public void LoadMap(Map map)
    {
        _controller.ImportMap(map);
        _canvas.Invalidate();
    }

    private Button CreateToolButton(string text, int left, EditorTool tool)
    {
        var button = new Button
        {
            Text = text,
            Left = left,
            Top = 10,
            Width = 90,
            Height = 40
        };

        button.Click += (_, _) => _controller.CurrentTool = tool;

        return button;
    }

    private Button CreateSimulationButton(string text, int left)
    {
        var button = new Button
        {
            Text = text,
            Left = left,
            Top = 10,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };

        button.Click += (_, _) => HandleSimulationButtonClick();

        return button;
    }

    private void HandleSimulationButtonClick()
    {
        if (!_controller.IsValidForSimulation())
        {
            MessageBox.Show(
                "Карта недействительна для симуляции!\n" +
                "Нужны: хотя бы 1 вход (зелёный), 1 выход (красный) И путь от входа к выходу по дорогам/перекрёсткам.",
                "Ошибка валидации",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var simulationForm = new FormSimulation(_controller.Map);
        simulationForm.Show();
        Hide();
    }

    private void Canvas_MouseClick(object? sender, MouseEventArgs e)
    {
        int x = e.X / CellSize;
        int y = e.Y / CellSize;

        if (e.Button == MouseButtons.Right)
        {
            _controller.HandleRightClick(x, y);
        }
        else if (e.Button == MouseButtons.Left)
        {
            if (_controller.CurrentTool != EditorTool.Road)
                _controller.HandleClick(x, y);
        }

        _canvas.Invalidate();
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
        _lastMouseCell = null;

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

    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        DrawGrid(e.Graphics);
        DrawElements(e.Graphics);
        DrawRoadPreview(e.Graphics);
    }

    private void DrawGrid(Graphics graphics)
    {
        using var pen = new Pen(Color.LightGray);

        for (int x = 0; x <= _canvas.Width; x += CellSize)
            graphics.DrawLine(pen, x, 0, x, _canvas.Height);

        for (int y = 0; y <= _canvas.Height; y += CellSize)
            graphics.DrawLine(pen, 0, y, _canvas.Width, y);
    }

    private void DrawElements(Graphics graphics)
    {
        foreach (var cell in _controller.Map.Cells)
        {
            if (cell.Element == null)
                continue;

            var rect = new Rectangle(
                cell.X * CellSize,
                cell.Y * CellSize,
                CellSize,
                CellSize);

            switch (cell.Element)
            {
                case RoadCell road:
                    graphics.FillRectangle(Brushes.Black, rect);
                    DrawArrow(graphics, rect, road.Direction);
                    break;
                case EntryPoint:
                    graphics.FillRectangle(Brushes.Green, rect);
                    break;
                case ExitPoint:
                    graphics.FillRectangle(Brushes.Red, rect);
                    break;
                case Crossroad crossroad:
                    var crossBrush = crossroad.TrafficLight.State == TrafficLightState.VerticalGreen
                        ? Brushes.LightBlue
                        : Brushes.Orange;
                    graphics.FillRectangle(crossBrush, rect);
                    break;
            }

            graphics.DrawRectangle(Pens.Black, rect);
        }
    }

    private void DrawRoadPreview(Graphics graphics)
    {
        // Временная "призрачная" дорога при перетаскивании
        if (_controller.CurrentTool != EditorTool.Road ||
            !_controller.RoadStartX.HasValue ||
            !_controller.CurrentMousePos.HasValue)
            return;

        int x0 = _controller.RoadStartX.Value;
        int y0 = _controller.RoadStartY.Value;
        int x1 = _controller.CurrentMousePos.Value.x;
        int y1 = _controller.CurrentMousePos.Value.y;

        bool horizontal = Math.Abs(x1 - x0) >= Math.Abs(y1 - y0);

        if (horizontal)
        {
            for (int cx = Math.Min(x0, x1); cx <= Math.Max(x0, x1); cx++)
            {
                var rect = new Rectangle(cx * CellSize, y0 * CellSize, CellSize, CellSize);
                using var brush = new SolidBrush(Color.FromArgb(128, Color.Blue));
                graphics.FillRectangle(brush, rect);
            }
        }
        else
        {
            for (int cy = Math.Min(y0, y1); cy <= Math.Max(y0, y1); cy++)
            {
                var rect = new Rectangle(x0 * CellSize, cy * CellSize, CellSize, CellSize);
                using var brush = new SolidBrush(Color.FromArgb(128, Color.Blue));
                graphics.FillRectangle(brush, rect);
            }
        }
    }

    private void DrawArrow(Graphics graphics, Rectangle rect, Direction direction)
    {
        var center = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
        float length = rect.Width * 0.25f;
        float headSize = rect.Width * 0.25f;

        var end = direction switch
        {
            Direction.Up => new PointF(center.X, center.Y - length),
            Direction.Down => new PointF(center.X, center.Y + length),
            Direction.Left => new PointF(center.X - length, center.Y),
            Direction.Right => new PointF(center.X + length, center.Y),
            _ => center
        };

        using var pen = new Pen(Color.White, 2);
        graphics.DrawLine(pen, center, end);

        var arrowHead = direction switch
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

        graphics.FillPolygon(Brushes.White, arrowHead);
    }
}