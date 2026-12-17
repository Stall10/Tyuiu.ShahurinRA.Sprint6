using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task5.V12.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task5.V12;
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
    private readonly DataGridView grid = new() { Name = "dataGridView", ReadOnly = true, AllowUserToAddRows = false, Dock = DockStyle.Left, Width = 330, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly Panel chart = new() { BackColor = Color.White, Dock = DockStyle.Fill, BorderStyle = BorderStyle.FixedSingle };
    private double[] values = Array.Empty<double>();
    public MainForm()
    {
        Text = "Спринт #6 — Задание 5, вариант 12"; Size = new Size(900, 520); StartPosition = FormStartPosition.CenterScreen;
        var button = new Button { Text = "Загрузить файл и построить диаграмму", Dock = DockStyle.Top, Height = 42 };
        grid.Columns.Add("Index", "№"); grid.Columns.Add("Value", "Число (не кратно 5)");
        chart.Paint += DrawChart; button.Click += (_, _) => LoadData();
        Controls.Add(chart); Controls.Add(grid); Controls.Add(button); Load += (_, _) => LoadBundledFile();
    }
    private void LoadBundledFile()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "InPutDataFileTask5V12.txt");
        if (File.Exists(path)) Display(new DataService().LoadFromDataFile(path));
    }
    private void LoadData()
    {
        using var dialog = new OpenFileDialog { Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*", FileName = "InPutDataFileTask5V12.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK) Display(new DataService().LoadFromDataFile(dialog.FileName));
    }
    private void Display(double[] data)
    {
        values = data; grid.Rows.Clear(); for (int i = 0; i < values.Length; i++) grid.Rows.Add(i + 1, values[i].ToString("0.000", CultureInfo.GetCultureInfo("ru-RU"))); chart.Invalidate();
    }
    private void DrawChart(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White); if (values.Length == 0) return;
        const int margin = 35; float w = chart.ClientSize.Width - 2 * margin, h = chart.ClientSize.Height - 2 * margin;
        double min = Math.Min(0, values.Min()), max = Math.Max(0, values.Max()); if (Math.Abs(max-min)<1e-12) max=min+1;
        float zeroY = margin + (float)(max/(max-min)*h); using var axis=new Pen(Color.Gray); e.Graphics.DrawLine(axis,margin,zeroY,margin+w,zeroY);
        float slot=w/values.Length, barWidth=Math.Max(2,slot*0.65f);
        for(int i=0;i<values.Length;i++){float x=margin+i*slot+(slot-barWidth)/2;float y=margin+(float)((max-values[i])/(max-min)*h);float top=Math.Min(y,zeroY),height=Math.Max(1,Math.Abs(zeroY-y));e.Graphics.FillRectangle(Brushes.SteelBlue,x,top,barWidth,height);}
    }
}
