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
    public partial class FormEditor : Form
    {
        private EditorController _controller;
        private Map _currentMap;

        // UI элементы
        private PictureBox _pictureBoxMap;
        private ToolStrip _toolStrip;
        private Button _btnSave;
        private Button _btnLoad;
        private Button _btnStartSimulation;

        public FormEditor()
        {
            InitializeComponent(); // Автосгенерированный метод
                                   // Инициализация контроллера и карты
            _currentMap = new Map(20, 15);
            _controller = new EditorController(_currentMap);

            SetupUI(); // Настройка интерфейса
        }

        private void SetupUI()
        {
            // Создание и настройка PictureBox для рисования карты
            _pictureBoxMap = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White
            };
            _pictureBoxMap.Paint += PictureBoxMap_Paint;
            _pictureBoxMap.MouseClick += PictureBoxMap_MouseClick;
            Controls.Add(_pictureBoxMap);

            // Создание панели инструментов сверху
            _toolStrip = new ToolStrip();
            // ... добавление кнопок
            Controls.Add(_toolStrip);
        }

        private void PictureBoxMap_Paint(object sender, PaintEventArgs e)
        {
            // Отрисовка карты из модели
            _currentMap.Draw(e.Graphics, 30); // 30px - размер клетки
        }

        private void PictureBoxMap_MouseClick(object sender, MouseEventArgs e)
        {
            // Обработка кликов для добавления элементов
            int cellX = e.X / 30;
            int cellY = e.Y / 30;
            _controller.AddCrossroad(cellX, cellY);
            _pictureBoxMap.Invalidate(); // Перерисовать
        }

        private void BtnStartSimulation_Click(object sender, EventArgs e)
        {
            // Запуск симуляции
            var simForm = new FormSimulation(_currentMap);
            simForm.Show();
            this.Hide(); // Скрыть редактор
        }
    }
}
