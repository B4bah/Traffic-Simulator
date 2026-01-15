// Models/DebugHelper.cs
using System;

namespace TrafficSimulator.Models
{
    public static class DebugHelper
    {
        public static void Log(string message)
        {
            System.Diagnostics.Debug.WriteLine($"[{DateTime.Now:HH:mm:ss.fff}] {message}");
        }

        public static void DumpMapInfo(Map map)
        {
            if (map == null)
            {
                Log("Map is NULL");
                return;
            }

            Log($"=== Map Info ===");
            Log($"Crossroads: {map.Crossroads?.Count ?? 0}");
            Log($"EntryPoints: {map.EntryPoints?.Count ?? 0}");
            Log($"ExitPoints: {map.ExitPoints?.Count ?? 0}");
            Log($"RoadSegments: {map.RoadSegments?.Count ?? 0}");

            if (map.Crossroads != null)
            {
                int i = 1;
                foreach (var cross in map.Crossroads)
                {
                    Log($"  {i++}. Crossroad {cross.Id} at {cross.Location}");
                }
            }
        }
    }
}