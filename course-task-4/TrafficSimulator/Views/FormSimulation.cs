using System.Drawing;
using System.Windows.Forms;
using System.Linq;

using TrafficSimulator.Controllers;
using TrafficSimulator.Models;

namespace TrafficSimulator.Views;

public class FormSimulation : Form
{
    private const int CellSize = 40;

    private Map _map;
    private SimulationController _controller;
    private Panel _canvas;
    private Button _nextStepButton;
    private Button _restartButton;
    private Label _statusLabel;
    private Label _stepLabel;

    public FormSimulation(Map map)
    {
        _map = map;

        InitializeForm();
        InitializeController();
        InitializeCanvas();
        InitializeLabels();
        InitializeButtons();
        BindEvents();
    }

    private void InitializeForm()
    {
        Text = "Traffic Simulator — Simulation";
        Width = _map.Width * CellSize + 100;
        Height = _map.Height * CellSize + 200;
    }

    private void InitializeController()
    {
        _controller = new SimulationController(_map);
    }

    private void InitializeCanvas()
    {
        _canvas = new Panel
        {
            Left = 20,
            Top = 120,
            Width = _map.Width * CellSize,
            Height = _map.Height * CellSize,
            BackColor = Color.White
        };

        // Двойная буферизация для плавного рисования
        typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(_canvas, true, null);

        Controls.Add(_canvas);
    }

    private void InitializeLabels()
    {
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

        _stepLabel = new Label
        {
            Text = "Шаг: 0",
            Left = 20,
            Top = 50,
            Width = 100,
            Height = 20
        };
        Controls.Add(_stepLabel);
    }

    private void InitializeButtons()
    {
        _nextStepButton = new Button
        {
            Text = "Следующий ход",
            Left = 20,
            Top = 80,
            Width = 120,
            Height = 30
        };
        Controls.Add(_nextStepButton);

        _restartButton = new Button
        {
            Text = "Перезапуск",
            Left = 150,
            Top = 80,
            Width = 100,
            Height = 30
        };
        Controls.Add(_restartButton);

        var editorButton = new Button
        {
            Text = "В редактор",
            Left = 260,
            Top = 80,
            Width = 100,
            Height = 30
        };
        Controls.Add(editorButton);

        editorButton.Click += (_, _) => HandleEditorButtonClick();
    }

    private void BindEvents()
    {
        _canvas.Paint += Canvas_Paint;
        _canvas.MouseClick += Canvas_MouseClick;
        _nextStepButton.Click += (_, _) => HandleNextStepClick();
        _restartButton.Click += (_, _) => HandleRestartClick();
        _controller.GameStatusChanged += OnGameStatusChanged;
    }

    private void HandleNextStepClick()
    {
        _controller.NextStep();
        UpdateStepLabel();
        _canvas.Invalidate();
    }

    private void HandleRestartClick()
    {
        _controller.Restart();
        _canvas.Invalidate();
    }

    private void HandleEditorButtonClick()
    {
        var editorForm = new FormEditor();
        editorForm.LoadMap(_map);
        editorForm.Show();
        Close();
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
            _nextStepButton.Enabled = false;
            MessageBox.Show(
                "Проигрыш! Все точки входа заняты. Невозможно создать новые машины.",
                "Игра окончена",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        else
        {
            _nextStepButton.Enabled = true;
        }
    }

    private void UpdateStepLabel()
    {
        if (int.TryParse(_stepLabel.Text.Split(':')[1].Trim(), out int currentStep))
        {
            _stepLabel.Text = $"Шаг: {currentStep + 1}";
        }
    }

    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        DrawGrid(e.Graphics);
        DrawElements(e.Graphics);
        DrawCars(e.Graphics);
        DrawStatusOverlay(e.Graphics);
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
        foreach (var cell in _map.Cells)
        {
            if (cell.Element == null)
                continue;

            var rect = new Rectangle(cell.X * CellSize, cell.Y * CellSize, CellSize, CellSize);

            switch (cell.Element)
            {
                case RoadCell road:
                    graphics.FillRectangle(Brushes.Black, rect);
                    DrawArrow(graphics, rect, road.Direction);
                    break;
                case EntryPoint:
                    graphics.FillRectangle(Brushes.Green, rect);

                    // Если EntryPoint свободен
                    if (!_controller.Cars.Any(c => c.CurrentCell == cell))
                    {
                        using var freeBrush = new SolidBrush(Color.FromArgb(100, Color.Lime));
                        graphics.FillRectangle(freeBrush, rect);
                    }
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

    private void DrawCars(Graphics graphics)
    {
        foreach (var car in _controller.Cars)
        {
            var rect = new Rectangle(car.X * CellSize + 6, car.Y * CellSize + 6, CellSize - 12, CellSize - 12);
            graphics.FillEllipse(Brushes.Yellow, rect);
            graphics.DrawEllipse(Pens.Black, rect);

            // Направление стрелкой
            DrawCarArrow(graphics, rect, car.Direction);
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

    private void DrawCarArrow(Graphics graphics, Rectangle rect, Direction direction)
    {
        var center = new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
        var end = direction switch
        {
            Direction.Up => new Point(center.X, rect.Top + 4),
            Direction.Down => new Point(center.X, rect.Bottom - 4),
            Direction.Left => new Point(rect.Left + 4, center.Y),
            Direction.Right => new Point(rect.Right - 4, center.Y),
            _ => center
        };

        using var pen = new Pen(Color.Red, 2);
        graphics.DrawLine(pen, center, end);
    }

    private void DrawStatusOverlay(Graphics graphics)
    {
        if (_controller.Status != GameStatus.GameOver)
            return;

        // Полупрозрачный красный оверлей
        using var overlayBrush = new SolidBrush(Color.FromArgb(150, 255, 0, 0));
        graphics.FillRectangle(overlayBrush, 0, 0, _canvas.Width, _canvas.Height);

        // Текст "ПРОИГРЫШ"
        using var font = new Font("Arial", 48, FontStyle.Bold);
        var text = "ПРОИГРЫШ";
        var textSize = graphics.MeasureString(text, font);
        var x = (_canvas.Width - textSize.Width) / 2;
        var y = (_canvas.Height - textSize.Height) / 2;

        // Тень текста
        graphics.DrawString(text, font, Brushes.Black, x + 2, y + 2);
        graphics.DrawString(text, font, Brushes.White, x, y);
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

        if (cell.Element is Crossroad crossroad)
        {
            crossroad.TrafficLight.Switch();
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