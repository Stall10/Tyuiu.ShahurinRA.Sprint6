using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task0.V2.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task0.V2;
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
public class MainForm : Form
{
    public MainForm()
    {
        Text = "Спринт #6 — Задание 0, вариант 2"; Size = new Size(520, 220); StartPosition = FormStartPosition.CenterScreen;
        var title = new Label { Text = "y(x) = (2x² − 1) / √(x² − 2), x = 3", AutoSize = true, Location = new Point(24, 24) };
        var button = new Button { Text = "Рассчитать", Location = new Point(24, 64), Size = new Size(130, 36) };
        var textBoxOut = new TextBox { Name = "textBoxOut", ReadOnly = true, Location = new Point(170, 68), Width = 180 };
        button.Click += (_, _) => textBoxOut.Text = new DataService().Calculate(3).ToString("F3", CultureInfo.GetCultureInfo("ru-RU"));
        Controls.AddRange(new Control[] { title, button, textBoxOut });
    }
}
