using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task2.V2.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task2.V2;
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
    private readonly DataGridView grid = new() { Name = "dataGridView", Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    public MainForm()
    {
        Text = "Спринт #6 — Задание 2, вариант 2"; Size = new Size(620, 480); StartPosition = FormStartPosition.CenterScreen;
        var button = new Button { Text = "Вычислить таблицу", Dock = DockStyle.Top, Height = 40 };
        button.Click += (_, _) => { grid.Rows.Clear(); var values = new DataService().GetMassFunction(-5, 5); for (int i = 0; i < values.Length; i++) grid.Rows.Add(i - 5, values[i].ToString("F2", CultureInfo.GetCultureInfo("ru-RU"))); };
        grid.Columns.Add("X", "x"); grid.Columns.Add("Fx", "F(x)");
        Controls.Add(grid); Controls.Add(button);
    }
}
