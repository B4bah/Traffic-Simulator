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