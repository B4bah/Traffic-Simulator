using System.Drawing;
using System.Windows.Forms;

namespace TrafficSimulator.Views;

/// <summary>
/// Панель с двойной буферизацией для плавной отрисовки
/// </summary>
public class BufferedPanel : Panel
{
    public BufferedPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }
}