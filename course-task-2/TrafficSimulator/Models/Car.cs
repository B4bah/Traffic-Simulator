//using System.Drawing;

//namespace TrafficSimulator.Models.Simulation
//{
//    public class Car
//    {
//        public PointF Position { get; set; } // Используем PointF для плавного движения
//        public Size Size { get; set; } = new Size(12, 12);
//        public Color Color { get; set; }
//        public ExitPoint TargetExit { get; set; }

//        // Маршрут и состояние движения
//        public System.Collections.Generic.List<RoadSegment> Route { get; set; }
//        public int CurrentSegmentIndex { get; set; } = 0;
//        public float ProgressOnSegment { get; set; } = 0f; // 0-1
//        public float Speed { get; set; } = 0.5f; // Скорость (0-1 за тик)

//        // Состояния машины
//        public enum CarState { Moving, WaitingAtLight, ReachedExit }
//        public CarState State { get; set; } = CarState.Moving;

//        private static Random _random = new Random();

//        public Car(Point startPosition, ExitPoint targetExit)
//        {
//            Position = startPosition;
//            TargetExit = targetExit;
//            Color = GenerateRandomColor();
//            Route = new System.Collections.Generic.List<RoadSegment>();
//        }

//        private Color GenerateRandomColor()
//        {
//            return Color.FromArgb(
//                _random.Next(150, 255),
//                _random.Next(50, 200),
//                _random.Next(50, 200)
//            );
//        }

//        public void CalculateNextPosition()
//        {
//            if (State == CarState.Moving && Route.Count > 0 && CurrentSegmentIndex < Route.Count)
//            {
//                var segment = Route[CurrentSegmentIndex];
//                ProgressOnSegment += Speed / segment.Length;

//                if (ProgressOnSegment >= 1.0f)
//                {
//                    ProgressOnSegment = 0f;
//                    CurrentSegmentIndex++;

//                    if (CurrentSegmentIndex >= Route.Count)
//                    {
//                        State = CarState.ReachedExit;
//                        return;
//                    }
//                }

//                UpdatePosition();
//            }
//        }

//        private void UpdatePosition()
//        {
//            if (CurrentSegmentIndex < Route.Count)
//            {
//                var segment = Route[CurrentSegmentIndex];
//                Point start = GetElementCenter(segment.Start);
//                Point end = GetElementCenter(segment.End);

//                Position = new PointF(
//                    start.X + (end.X - start.X) * ProgressOnSegment,
//                    start.Y + (end.Y - start.Y) * ProgressOnSegment
//                );
//            }
//        }

//        private Point GetElementCenter(MapElement element)
//        {
//            return new Point(
//                element.Location.X + element.Size.Width / 2,
//                element.Location.Y + element.Size.Height / 2
//            );
//        }

//        public RectangleF GetBounds()
//        {
//            return new RectangleF(
//                Position.X - Size.Width / 2,
//                Position.Y - Size.Height / 2,
//                Size.Width,
//                Size.Height
//            );
//        }
//    }
//}