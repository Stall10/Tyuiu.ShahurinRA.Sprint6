using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task1.V5.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task1.V5;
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
        Text = "Спринт #6 — Задание 1, вариант 5"; Size = new Size(520, 470); StartPosition = FormStartPosition.CenterScreen;
        var title = new Label { Text = "Таблица F(x) на отрезке [−5; 5]", AutoSize = true, Location = new Point(20, 18) };
        var button = new Button { Text = "Вычислить", Location = new Point(20, 48), Size = new Size(120, 34) };
        var textBoxOut = new TextBox { Name = "textBoxOut", Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Location = new Point(20, 94), Size = new Size(450, 320), Font = new Font("Consolas", 11) };
        button.Click += (_, _) => textBoxOut.Lines = new DataService().GetMassFunction(-5, 5).Select(v => v.ToString("0.##", CultureInfo.GetCultureInfo("ru-RU"))).ToArray();
        Controls.AddRange(new Control[] { title, button, textBoxOut });
    }
}
