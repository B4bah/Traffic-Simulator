using Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrafficSimulator
{
    public partial class FormSimulation : Form
    {
        private SimulationController _controller;
        private Map _gameMap;
        private System.Windows.Forms.Timer _gameTimer;
        private int _currentTick = 0;

        private PictureBox _pictureBoxGame;
        private Button _btnPause;
        private Label _lblStatus;

        public FormSimulation(Map map)
        {
            InitializeComponent();
            _gameMap = map;
            _controller = new SimulationController(_gameMap);

            SetupGameUI();
            StartSimulation();
        }

        private void SetupGameUI()
        {
            // PictureBox для отрисовки игрового процесса
            _pictureBoxGame = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            _pictureBoxGame.Paint += PictureBoxGame_Paint;
            _pictureBoxGame.MouseClick += PictureBoxGame_MouseClick;
            Controls.Add(_pictureBoxGame);

            // Таймер для игрового цикла
            _gameTimer = new System.Windows.Forms.Timer
            {
                Interval = 200 // 200 мс = 5 кадров в секунду
            };
            _gameTimer.Tick += GameTimer_Tick;

            // Панель управления снизу
            var panel = new Panel { Dock = DockStyle.Bottom, Height = 40 };
            _btnPause = new Button { Text = "Пауза", Location = new Point(10, 8) };
            _btnPause.Click += BtnPause_Click;
            panel.Controls.Add(_btnPause);
            Controls.Add(panel);
        }

        private void StartSimulation()
        {
            _gameTimer.Start();
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            _currentTick++;
            _controller.ProcessTick(_currentTick);

            if (_gameMap.AreAllEntriesBlocked())
            {
                _gameTimer.Stop();
                MessageBox.Show("Проигрыш! Все входы заблокированы.");
                this.Close();
            }

            _pictureBoxGame.Invalidate(); // Перерисовать кадр
        }

        private void PictureBoxGame_Paint(object sender, PaintEventArgs e)
        {
            _gameMap.Draw(e.Graphics, 30);
        }

        private void PictureBoxGame_MouseClick(object sender, MouseEventArgs e)
        {
            // Обработка кликов по светофорам
            int cellX = e.X / 30;
            int cellY = e.Y / 30;
            var element = _gameMap.GetElementAt(cellX, cellY);

            var crossroad = element as Crossroad;
            if (crossroad != null)
            {
                crossroad.TrafficLight.SwitchState();
                _pictureBoxGame.Invalidate();
            }
        }

        private void BtnPause_Click(object sender, EventArgs e)
        {
            _gameTimer.Enabled = !_gameTimer.Enabled;
            _btnPause.Text = _gameTimer.Enabled ? "Пауза" : "Продолжить";
        }
    }
}
