using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task4.V19.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task4.V19;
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
    private readonly TextBox textBoxOut = new() { Name = "textBoxOut", Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Font = new Font("Consolas", 10) };
    private readonly Panel graph = new() { BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
    private readonly Label status = new() { AutoSize = true };
    private double[] values = Array.Empty<double>();
    public MainForm()
    {
        Text = "Спринт #6 — Задание 4, вариант 19"; Size = new Size(1000, 620); StartPosition = FormStartPosition.CenterScreen;
        var button = new Button { Text = "Построить график и сохранить", Dock = DockStyle.Top, Height = 42 };
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 270 };
        split.Panel1.Controls.Add(textBoxOut); textBoxOut.Dock = DockStyle.Fill;
        split.Panel2.Controls.Add(graph); graph.Dock = DockStyle.Fill; graph.Paint += DrawGraph;
        button.Click += (_, _) => CalculateAndSave();
        Controls.Add(split); Controls.Add(status); Controls.Add(button); status.Dock = DockStyle.Bottom;
    }
    private void CalculateAndSave()
    {
        values = new DataService().GetMassFunction(-5, 5);
        textBoxOut.Text = "x\tF(x)" + Environment.NewLine + string.Join(Environment.NewLine, values.Select((v, i) => (i - 5) + "\t" + v.ToString("F2", CultureInfo.GetCultureInfo("ru-RU"))));
        graph.Invalidate();
        string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask4V19.txt");
        File.WriteAllText(path, textBoxOut.Text); status.Text = "Файл сохранён: " + path;
    }
    private void DrawGraph(object? sender, PaintEventArgs e)
    {
        e.Graphics.Clear(Color.White); if (values.Length < 2) return;
        const float margin = 35; float w = graph.ClientSize.Width - 2 * margin, h = graph.ClientSize.Height - 2 * margin;
        double min = values.Min(), max = values.Max(); if (Math.Abs(max - min) < 1e-12) max = min + 1;
        using var pen = new Pen(Color.RoyalBlue, 2); using var axis = new Pen(Color.Gray, 1);
        float zeroY = margin + (float)((max / (max - min)) * h); e.Graphics.DrawLine(axis, margin, zeroY, margin + w, zeroY); e.Graphics.DrawLine(axis, margin, margin, margin, margin + h);
        var points = values.Select((v, i) => new PointF(margin + i * w / (values.Length - 1), margin + (float)((max - v) / (max - min) * h))).ToArray();
        e.Graphics.DrawLines(pen, points);
        foreach (var point in points) e.Graphics.FillEllipse(Brushes.DarkBlue, point.X - 3, point.Y - 3, 6, 6);
    }
}
