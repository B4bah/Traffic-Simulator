//using System;
//using System.Drawing;
//using System.Windows.Forms;
//using TrafficSimulator.Models;
//using TrafficSimulator.Controllers;

//namespace TrafficSimulator.Views.Simulation
//{
//    public partial class FormSimulation : Form
//    {
//        public Map CurrentMap { get; set; }
//        public CarGenerator CarGenerator { get; set; }
//        private SimulationController _controller;
//        private System.Diagnostics.Stopwatch _frameTimer;
//        private float _lastFrameTime;

//        public FormSimulation()
//        {
//            InitializeComponent();
//            _controller = new SimulationController(this);
//            _frameTimer = new System.Diagnostics.Stopwatch();

//            // Настройка таймера игры
//            gameTimer.Interval = 50; // 20 FPS
//            gameTimer.Tick += GameTimer_Tick;
//        }

//        public void LoadMap(Map map)
//        {
//            _controller.Initialize(map);
//            panelSimulation.Invalidate();
//        }

//        public void StartGameLoop()
//        {
//            _frameTimer.Start();
//            gameTimer.Start();
//        }

//        public void RefreshView()
//        {
//            panelSimulation.Invalidate();
//        }

//        private void GameTimer_Tick(object sender, EventArgs e)
//        {
//            float deltaTime = _frameTimer.ElapsedMilliseconds / 1000.0f;
//            _controller.Update(deltaTime);
//            _frameTimer.Restart();
//        }

//        private void panelSimulation_Paint(object sender, PaintEventArgs e)
//        {
//            e.Graphics.Clear(Color.LightGray);

//            if (CurrentMap != null)
//            {
//                // Рисуем дороги
//                foreach (var road in CurrentMap.RoadSegments)
//                {
//                    if (road.Start != null && road.End != null)
//                    {
//                        Point start = GetElementCenter(road.Start);
//                        Point end = GetElementCenter(road.End);

//                        using (Pen roadPen = new Pen(Color.DarkGray, 4))
//                        {
//                            e.Graphics.DrawLine(roadPen, start, end);
//                        }
//                    }
//                }

//                // Рисуем перекрестки
//                foreach (var crossroad in CurrentMap.Crossroads)
//                {
//                    Rectangle rect = new Rectangle(crossroad.Location, crossroad.Size);

//                    // Цвет в зависимости от состояния светофора
//                    Brush crossroadBrush = crossroad.TrafficLight.CurrentState switch
//                    {
//                        TrafficLight.LightState.StraightOnly => Brushes.Green,
//                        TrafficLight.LightState.RightOnly => Brushes.Orange,
//                        _ => Brushes.Red
//                    };

//                    e.Graphics.FillRectangle(crossroadBrush, rect);
//                    e.Graphics.DrawRectangle(Pens.Black, rect);
//                    e.Graphics.DrawString("X", this.Font, Brushes.White,
//                        crossroad.Location.X + 10, crossroad.Location.Y + 10);
//                }

//                // Рисуем точки входа/выхода
//                foreach (var entry in CurrentMap.EntryPoints)
//                {
//                    Rectangle rect = new Rectangle(entry.Location, entry.Size);
//                    e.Graphics.FillEllipse(Brushes.LightGreen, rect);
//                    e.Graphics.DrawEllipse(Pens.DarkGreen, rect);
//                }

//                foreach (var exit in CurrentMap.ExitPoints)
//                {
//                    Rectangle rect = new Rectangle(exit.Location, exit.Size);
//                    e.Graphics.FillEllipse(Brushes.LightCoral, rect);
//                    e.Graphics.DrawEllipse(Pens.DarkRed, rect);
//                }

//                // Рисуем машины
//                if (CarGenerator != null)
//                {
//                    CarGenerator.Draw(e.Graphics);
//                }
//            }
//        }

//        private Point GetElementCenter(MapElement element)
//        {
//            return new Point(
//                element.Location.X + element.Size.Width / 2,
//                element.Location.Y + element.Size.Height / 2
//            );
//        }

//        private void panelSimulation_MouseClick(object sender, MouseEventArgs e)
//        {
//            if (CurrentMap != null)
//            {
//                // Проверяем, кликнули ли на перекресток для переключения светофора
//                foreach (var crossroad in CurrentMap.Crossroads)
//                {
//                    if (new Rectangle(crossroad.Location, crossroad.Size).Contains(e.Location))
//                    {
//                        _controller.ToggleTrafficLight(crossroad);
//                        break;
//                    }
//                }
//            }
//        }

//        private void btnPause_Click(object sender, EventArgs e)
//        {
//            gameTimer.Enabled = !gameTimer.Enabled;
//            buttonPause.Text = gameTimer.Enabled ? "Pause" : "Resume";
//        }
//    }
//}
