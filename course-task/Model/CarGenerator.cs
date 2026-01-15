using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class CarGenerator
    {
        private Map _map;
        private Random _random = new Random();

        public CarGenerator(Map map)
        {
            _map = map;
        }

        public List<Car> GenerateCars(int currentTick, List<ExitPoint> availableExits)
        {
            var newCars = new List<Car>();
            var entries = _map.Elements.OfType<EntryPoint>();

            foreach (var entry in entries)
            {
                // Выбираем случайный выход
                if (availableExits.Count == 0) continue;
                var targetExit = availableExits[_random.Next(availableExits.Count)];

                var newCar = entry.TrySpawnCar(currentTick, targetExit);
                if (newCar != null)
                {
                    newCars.Add(newCar);
                }
            }

            return newCars;
        }
    }
}
