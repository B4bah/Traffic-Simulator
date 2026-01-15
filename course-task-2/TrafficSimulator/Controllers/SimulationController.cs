//using TrafficSimulator.Models;
//using TrafficSimulator.Views.Simulation;
//using System.Windows.Forms;

//namespace TrafficSimulator.Controllers
//{
//    public class SimulationController
//    {
//        private FormSimulation _simulationForm;
//        private Map _currentMap;
//        private CarGenerator _carGenerator;
//        private System.Diagnostics.Stopwatch _gameTimer;
//        private bool _isRunning = false;

//        public SimulationController(FormSimulation form)
//        {
//            _simulationForm = form;
//            _gameTimer = new System.Diagnostics.Stopwatch();
//        }

//        public void Initialize(Map map)
//        {
//            _currentMap = map;
//            _carGenerator = new CarGenerator(map);
//            _simulationForm.CurrentMap = map;
//            _simulationForm.CarGenerator = _carGenerator;
//        }

//        public void StartSimulation()
//        {
//            _isRunning = true;
//            _gameTimer.Start();
//            _simulationForm.StartGameLoop();
//        }

//        public void StopSimulation()
//        {
//            _isRunning = false;
//            _gameTimer.Stop();
//        }

//        public void Update(float deltaTime)
//        {
//            if (_isRunning && _carGenerator != null)
//            {
//                _carGenerator.Update(deltaTime);
//                _simulationForm.RefreshView();

//                // Проверка на проигрыш (если машина не может появиться)
//                // Это упрощенная проверка
//                if (_carGenerator.ActiveCars.Count > 20) // Например, максимум 20 машин
//                {
//                    StopSimulation();
//                    MessageBox.Show("Game Over! Too many cars on the road.",
//                        "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
//                }
//            }
//        }

//        public void ToggleTrafficLight(Crossroad crossroad)
//        {
//            if (crossroad?.TrafficLight != null)
//            {
//                crossroad.TrafficLight.SwitchState();
//                _simulationForm.RefreshView();
//            }
//        }
//    }
//}