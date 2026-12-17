using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task3.V19.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task3.V19;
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
    private int[,] matrix = { {4,32,-20,27,21}, {17,15,-1,-2,-1}, {-3,18,12,-10,29}, {7,-15,2,-8,12}, {-10,25,5,27,21} };
    public MainForm()
    {
        Text = "Спринт #6 — Задание 3, вариант 19"; Size = new Size(720, 440); StartPosition = FormStartPosition.CenterScreen;
        var button = new Button { Text = "Сортировать по пятому столбцу", Dock = DockStyle.Top, Height = 42 };
        for (int c = 0; c < 5; c++) grid.Columns.Add("C" + c, "Столбец " + (c + 1));
        ShowMatrix(matrix); button.Click += (_, _) => { matrix = new DataService().Calculate(matrix); ShowMatrix(matrix); };
        Controls.Add(grid); Controls.Add(button);
    }
    private void ShowMatrix(int[,] data) { grid.Rows.Clear(); for (int r = 0; r < data.GetLength(0); r++) { var row = new object[data.GetLength(1)]; for (int c = 0; c < row.Length; c++) row[c] = data[r,c]; grid.Rows.Add(row); } }
}
