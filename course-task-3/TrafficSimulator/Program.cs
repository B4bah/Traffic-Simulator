using TrafficSimulator.Views;
using TrafficSimulator.Models;

namespace TrafficSimulator;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormEditor());
    }
}


//using TrafficSimulator.Models;
//using TrafficSimulator.Views;
//using TrafficSimulator.Controllers;

//namespace TrafficSimulator
//{
//    internal static class Program
//    {
//        [STAThread]
//        static void Main()
//        {
//            ApplicationConfiguration.Initialize();

//            // Создаём редактор
//            var editor = new FormEditor();

//            // Добавляем кнопку "Тестовая симуляция" для быстрого запуска карты
//            var testSimBtn = new Button
//            {
//                Text = "Тестовая симуляция",
//                Left = 660,
//                Top = 10
//            };
//            testSimBtn.Click += (_, _) =>
//            {
//                // Создаём маленькую карту 5x5
//                var map = new Map(5, 5);

//                // EntryPoint
//                map.PlaceElement(new EntryPoint(0, 2));

//                // Дорога вправо
//                map.PlaceElement(new RoadCell(1, 2, Direction.Right));
//                map.PlaceElement(new RoadCell(2, 2, Direction.Right));
//                map.PlaceElement(new RoadCell(3, 2, Direction.Right));

//                // ExitPoint
//                map.PlaceElement(new ExitPoint(4, 2));

//                // Запуск симуляции
//                FormSimulation sim = new FormSimulation(map);
//                sim.Show();
//                editor.Hide(); // скрываем редактор
//            };

//            editor.Controls.Add(testSimBtn);

//            Application.Run(editor);
//        }
//    }
//}
