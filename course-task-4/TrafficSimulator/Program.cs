using System.Drawing.Design;
using TrafficSimulator.Views;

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