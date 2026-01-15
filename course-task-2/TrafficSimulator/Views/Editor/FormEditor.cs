using System;
using System.Drawing;
using System.Windows.Forms;
using TrafficSimulator.Controllers;
using TrafficSimulator.Models;

namespace TrafficSimulator.Views.Editor
{
    public partial class FormEditor : Form
    {
        public event MouseEventHandler PanelMapMouseClick;
        public event EventHandler ToolStripButtonAddCrossroadClick;
        public event EventHandler ToolStripButtonAddEntryClick;
        public event EventHandler ToolStripButtonAddExitClick;
        public event EventHandler ToolStripButtonAddRoadClick;
        public event EventHandler SaveToolStripButtonSaveClick;
        public event EventHandler ToolStripButtonTestSceneClick;
        public event EventHandler ToolStripButtonLoadClick;

        public Map CurrentMap { get; set; }
        private EditorController _controller;
        private int _gridSize = 20;
        private bool _showGrid = true;
        private Pen _gridPen = new Pen(Color.LightGray, 1);

        public FormEditor()
        {
            InitializeComponent();
            _controller = new EditorController(this);

            // Подписываем события
            this.panelMap.MouseClick += (sender, e) => PanelMapMouseClick?.Invoke(sender, e);
            this.toolStripButtonAddCrossroad.Click += (sender, e) => ToolStripButtonAddCrossroadClick?.Invoke(sender, e);
            this.toolStripButtonAddEntry.Click += (sender, e) => ToolStripButtonAddEntryClick?.Invoke(sender, e);
            this.toolStripButtonAddExit.Click += (sender, e) => ToolStripButtonAddExitClick?.Invoke(sender, e);
            this.toolStripButtonAddRoad.Click += (sender, e) => ToolStripButtonAddRoadClick?.Invoke(sender, e);
            this.toolStripButtonSave.Click += (sender, e) => SaveToolStripButtonSaveClick?.Invoke(sender, e);
            this.toolStripButtonTestScene.Click += (sender, e) => ToolStripButtonTestSceneClick?.Invoke(sender, e);
            this.toolStripButtonLoad.Click += (sender, e) => ToolStripButtonLoadClick?.Invoke(sender, e);

            this.panelMap.Paint += panelMap_Paint;
        }

        public void RefreshMap(Map map)
        {
            CurrentMap = map;
            DebugHelper.DumpMapInfo(map);
            panelMap.Invalidate();
        }

        public void SetStatusText(string text)
        {
            if (statusLabelInfo != null)
                statusLabelInfo.Text = text;
        }

        private void panelMap_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            // Рисуем сетку
            if (_showGrid)
            {
                for (int x = 0; x < panelMap.Width; x += _gridSize)
                    e.Graphics.DrawLine(_gridPen, x, 0, x, panelMap.Height);
                for (int y = 0; y < panelMap.Height; y += _gridSize)
                    e.Graphics.DrawLine(_gridPen, 0, y, panelMap.Width, y);
            }

            if (CurrentMap == null) return;

            // Рисуем дороги (сначала, чтобы они были под элементами)
            if (CurrentMap.RoadSegments != null)
            {
                foreach (var road in CurrentMap.RoadSegments)
                {
                    if (road.Start != null && road.End != null)
                    {
                        Point start = new Point(
                            road.Start.Location.X + road.Start.Size.Width / 2,
                            road.Start.Location.Y + road.Start.Size.Height / 2);
                        Point end = new Point(
                            road.End.Location.X + road.End.Size.Width / 2,
                            road.End.Location.Y + road.End.Size.Height / 2);

                        e.Graphics.DrawLine(Pens.DarkGray, start, end);
                    }
                }
            }

            // Рисуем перекрестки
            if (CurrentMap.Crossroads != null)
            {
                foreach (var cross in CurrentMap.Crossroads)
                {
                    Rectangle rect = new Rectangle(cross.Location, cross.Size);
                    e.Graphics.FillRectangle(Brushes.LightGray, rect);
                    e.Graphics.DrawRectangle(Pens.Black, rect);
                    e.Graphics.DrawLine(Pens.Black, rect.Left, rect.Top, rect.Right, rect.Bottom);
                    e.Graphics.DrawLine(Pens.Black, rect.Right, rect.Top, rect.Left, rect.Bottom);
                }
            }

            // Рисуем точки входа (зеленые треугольники)
            if (CurrentMap.EntryPoints != null)
            {
                foreach (var entry in CurrentMap.EntryPoints)
                {
                    Rectangle rect = new Rectangle(entry.Location, entry.Size);
                    Point[] triangle = new Point[3];

                    switch (entry.EntryDirection)
                    {
                        case EntryPoint.Direction.Right:
                            triangle[0] = new Point(rect.Right, rect.Top + rect.Height / 2);
                            triangle[1] = new Point(rect.Left, rect.Top);
                            triangle[2] = new Point(rect.Left, rect.Bottom);
                            break;
                        case EntryPoint.Direction.Left:
                            triangle[0] = new Point(rect.Left, rect.Top + rect.Height / 2);
                            triangle[1] = new Point(rect.Right, rect.Top);
                            triangle[2] = new Point(rect.Right, rect.Bottom);
                            break;
                        case EntryPoint.Direction.Up:
                            triangle[0] = new Point(rect.Left + rect.Width / 2, rect.Top);
                            triangle[1] = new Point(rect.Left, rect.Bottom);
                            triangle[2] = new Point(rect.Right, rect.Bottom);
                            break;
                        case EntryPoint.Direction.Down:
                            triangle[0] = new Point(rect.Left + rect.Width / 2, rect.Bottom);
                            triangle[1] = new Point(rect.Left, rect.Top);
                            triangle[2] = new Point(rect.Right, rect.Top);
                            break;
                    }

                    e.Graphics.FillPolygon(Brushes.LightGreen, triangle);
                    e.Graphics.DrawPolygon(Pens.DarkGreen, triangle);
                }
            }

            // Рисуем точки выхода (красные квадраты с X)
            if (CurrentMap.ExitPoints != null)
            {
                foreach (var exit in CurrentMap.ExitPoints)
                {
                    Rectangle rect = new Rectangle(exit.Location, exit.Size);
                    e.Graphics.FillRectangle(Brushes.LightCoral, rect);
                    e.Graphics.DrawRectangle(Pens.DarkRed, rect);
                    e.Graphics.DrawLine(Pens.DarkRed,
                        rect.Left + 5, rect.Top + 5,
                        rect.Right - 5, rect.Bottom - 5);
                    e.Graphics.DrawLine(Pens.DarkRed,
                        rect.Right - 5, rect.Top + 5,
                        rect.Left + 5, rect.Bottom - 5);
                }
            }
        }
    }
}