using TrafficSimulator.Models;
using TrafficSimulator.Views.Editor;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;

namespace TrafficSimulator.Controllers
{
    public class EditorController
    {
        private Map _currentMap;
        private FormEditor _editorForm;
        private int _gridSize = 20;

        public enum ToolMode { None, AddCrossroad, AddEntry, AddExit, AddRoad, Delete }
        public ToolMode ActiveTool { get; set; } = ToolMode.None;

        private MapElement _firstSelectedElement = null;

        public EditorController(FormEditor form)
        {
            _editorForm = form;
            _currentMap = new Map();

            // Подписываемся на события формы
            _editorForm.PanelMapMouseClick += OnMapPanelClicked;
            _editorForm.ToolStripButtonAddCrossroadClick += (sender, e) => ActiveTool = ToolMode.AddCrossroad;
            _editorForm.ToolStripButtonAddEntryClick += (sender, e) => ActiveTool = ToolMode.AddEntry;
            _editorForm.ToolStripButtonAddExitClick += (sender, e) => ActiveTool = ToolMode.AddExit;
            _editorForm.ToolStripButtonAddRoadClick += (sender, e) => ActiveTool = ToolMode.AddRoad;
            _editorForm.SaveToolStripButtonSaveClick += SaveMap;
            _editorForm.ToolStripButtonTestSceneClick += (sender, e) => CreateTestScene();
            _editorForm.ToolStripButtonLoadClick += (sender, e) => LoadMapButton_Click();
        }

        private void OnMapPanelClicked(object sender, MouseEventArgs e)
        {
            Point clickPoint = new Point(e.X, e.Y);

            // Привязываем к сетке
            Point snappedPoint = new Point(
                (clickPoint.X / _gridSize) * _gridSize,
                (clickPoint.Y / _gridSize) * _gridSize
            );

            DebugHelper.Log($"Clicked at {clickPoint}, snapped to {snappedPoint}");

            if (ActiveTool == ToolMode.AddRoad)
            {
                MapElement element = FindElementAtPoint(clickPoint);

                if (element != null)
                {
                    if (_firstSelectedElement == null)
                    {
                        _firstSelectedElement = element;
                        _editorForm.SetStatusText($"First point selected: {element.GetType().Name}");
                    }
                    else
                    {
                        // Не создаем дорогу к самому себе
                        if (_firstSelectedElement == element)
                        {
                            _editorForm.SetStatusText("Cannot create road to the same element");
                            _firstSelectedElement = null;
                            return;
                        }

                        var road = new RoadSegment(_firstSelectedElement, element);
                        _currentMap.RoadSegments.Add(road);
                        _editorForm.RefreshMap(_currentMap);
                        _editorForm.SetStatusText($"Road created");
                        _firstSelectedElement = null;
                    }
                }
                else
                {
                    _editorForm.SetStatusText("Click on an element (crossroad or entry/exit point)");
                }
            }
            else
            {
                _firstSelectedElement = null;

                switch (ActiveTool)
                {
                    case ToolMode.AddCrossroad:
                        // Проверяем, нет ли элемента в этой позиции
                        if (FindElementAtPoint(clickPoint) == null)
                        {
                            var crossroad = new Crossroad(snappedPoint, _currentMap.GetNextId());
                            _currentMap.Crossroads.Add(crossroad);
                            _editorForm.RefreshMap(_currentMap);
                            _editorForm.SetStatusText($"Crossroad added at ({snappedPoint.X}, {snappedPoint.Y})");
                        }
                        break;

                    case ToolMode.AddEntry:
                        if (FindElementAtPoint(clickPoint) == null)
                        {
                            var entry = new EntryPoint(snappedPoint, EntryPoint.Direction.Right)
                            {
                                Id = _currentMap.GetNextId()
                            };
                            _currentMap.EntryPoints.Add(entry);
                            _editorForm.RefreshMap(_currentMap);
                            _editorForm.SetStatusText($"Entry point added at ({snappedPoint.X}, {snappedPoint.Y})");
                        }
                        break;

                    case ToolMode.AddExit:
                        if (FindElementAtPoint(clickPoint) == null)
                        {
                            var exit = new ExitPoint(snappedPoint)
                            {
                                Id = _currentMap.GetNextId()
                            };
                            _currentMap.ExitPoints.Add(exit);
                            _editorForm.RefreshMap(_currentMap);
                            _editorForm.SetStatusText($"Exit point added at ({snappedPoint.X}, {snappedPoint.Y})");
                        }
                        break;
                }
            }
        }

        private MapElement FindElementAtPoint(Point point)
        {
            // Ищем с небольшим допуском
            int tolerance = 15;

            foreach (var crossroad in _currentMap.Crossroads)
            {
                Rectangle rect = new Rectangle(
                    crossroad.Location.X - tolerance / 2,
                    crossroad.Location.Y - tolerance / 2,
                    crossroad.Size.Width + tolerance,
                    crossroad.Size.Height + tolerance);

                if (rect.Contains(point))
                    return crossroad;
            }

            foreach (var entry in _currentMap.EntryPoints)
            {
                Rectangle rect = new Rectangle(
                    entry.Location.X - tolerance / 2,
                    entry.Location.Y - tolerance / 2,
                    entry.Size.Width + tolerance,
                    entry.Size.Height + tolerance);

                if (rect.Contains(point))
                    return entry;
            }

            foreach (var exit in _currentMap.ExitPoints)
            {
                Rectangle rect = new Rectangle(
                    exit.Location.X - tolerance / 2,
                    exit.Location.Y - tolerance / 2,
                    exit.Size.Width + tolerance,
                    exit.Size.Height + tolerance);

                if (rect.Contains(point))
                    return exit;
            }

            return null;
        }

        private void SaveMap(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Map files (*.map)|*.map|All files (*.*)|*.*";
            dialog.Title = "Save Map";
            dialog.DefaultExt = "map";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var serializer = new System.Xml.Serialization.XmlSerializer(typeof(Map));
                    using (var writer = new System.IO.StreamWriter(dialog.FileName))
                    {
                        serializer.Serialize(writer, _currentMap);
                    }

                    MessageBox.Show($"Map saved to {dialog.FileName}", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadMapButton_Click()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Map files (*.map)|*.map|All files (*.*)|*.*";
            dialog.Title = "Load Map";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                LoadMap(dialog.FileName);
            }
        }

        public void LoadMap(string filePath)
        {
            try
            {
                var serializer = new System.Xml.Serialization.XmlSerializer(typeof(Map));
                using (var reader = new System.IO.StreamReader(filePath))
                {
                    _currentMap = (Map)serializer.Deserialize(reader);
                }

                // Восстанавливаем ссылки
                _currentMap.RebuildReferences();

                _editorForm.RefreshMap(_currentMap);
                _editorForm.SetStatusText($"Loaded: {System.IO.Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CreateTestScene()
        {
            _currentMap = new Map();

            // Создаем простую сетку 3x3
            for (int x = 1; x <= 3; x++)
            {
                for (int y = 1; y <= 3; y++)
                {
                    var crossroad = new Crossroad(
                        new Point(x * 3 * _gridSize, y * 3 * _gridSize),
                        _currentMap.GetNextId()
                    );
                    _currentMap.Crossroads.Add(crossroad);
                }
            }

            // Создаем точки входа и выхода
            var entry = new EntryPoint(new Point(2 * _gridSize, 2 * _gridSize), EntryPoint.Direction.Right)
            {
                Id = _currentMap.GetNextId()
            };
            _currentMap.EntryPoints.Add(entry);

            var exit = new ExitPoint(new Point(8 * _gridSize, 8 * _gridSize))
            {
                Id = _currentMap.GetNextId()
            };
            _currentMap.ExitPoints.Add(exit);

            // Создаем горизонтальные дороги
            for (int y = 1; y <= 3; y++)
            {
                for (int x = 1; x < 3; x++)
                {
                    var startIndex = (y - 1) * 3 + (x - 1);
                    var endIndex = (y - 1) * 3 + x;

                    if (startIndex < _currentMap.Crossroads.Count && endIndex < _currentMap.Crossroads.Count)
                    {
                        _currentMap.RoadSegments.Add(new RoadSegment(
                            _currentMap.Crossroads[startIndex],
                            _currentMap.Crossroads[endIndex]
                        ));
                    }
                }
            }

            // Создаем вертикальные дороги
            for (int x = 1; x <= 3; x++)
            {
                for (int y = 1; y < 3; y++)
                {
                    var startIndex = (y - 1) * 3 + (x - 1);
                    var endIndex = y * 3 + (x - 1);

                    if (startIndex < _currentMap.Crossroads.Count && endIndex < _currentMap.Crossroads.Count)
                    {
                        _currentMap.RoadSegments.Add(new RoadSegment(
                            _currentMap.Crossroads[startIndex],
                            _currentMap.Crossroads[endIndex]
                        ));
                    }
                }
            }

            // Подключаем точку входа к первому перекрестку
            if (_currentMap.Crossroads.Count > 0)
            {
                _currentMap.RoadSegments.Add(new RoadSegment(entry, _currentMap.Crossroads[0]));
            }

            // Подключаем точку выхода к последнему перекрестку
            if (_currentMap.Crossroads.Count > 0)
            {
                _currentMap.RoadSegments.Add(new RoadSegment(
                    _currentMap.Crossroads[_currentMap.Crossroads.Count - 1],
                    exit
                ));
            }

            _editorForm.RefreshMap(_currentMap);
            _editorForm.SetStatusText("Test scene created");
        }

        public Map GetCurrentMap()
        {
            return _currentMap;
        }
    }
}