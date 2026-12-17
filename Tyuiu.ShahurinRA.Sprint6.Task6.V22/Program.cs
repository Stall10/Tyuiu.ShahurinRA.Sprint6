using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task6.V22.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task6.V22;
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
    private readonly TextBox textBoxIn = new() { Name = "textBoxIn", Multiline = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
    private readonly TextBox textBoxOut = new() { Name = "textBoxOut", Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill, Font = new Font("Consolas", 10) };
    private string? filePath;
    public MainForm()
    {
        Text = "Спринт #6 — Задание 6, вариант 22"; Size = new Size(900, 560); StartPosition = FormStartPosition.CenterScreen;
        var open = new Button { Text = "Открыть файл", AutoSize = true }; var process = new Button { Text = "Первое слово каждой строки", AutoSize = true };
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46 }; buttons.Controls.AddRange(new Control[] { open, process });
        var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 430 }; split.Panel1.Controls.Add(textBoxIn); split.Panel2.Controls.Add(textBoxOut);
        open.Click += (_, _) => OpenInput(); process.Click += (_, _) => { if (filePath != null) textBoxOut.Text = new DataService().CollectTextFromFile(filePath); };
        Controls.Add(split); Controls.Add(buttons);
    }
    private void OpenInput()
    {
        using var dialog = new OpenFileDialog { Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*", FileName = "InPutDataFileTask6V22.txt" };
        if (dialog.ShowDialog(this) == DialogResult.OK) { filePath = dialog.FileName; textBoxIn.Text = File.ReadAllText(filePath); textBoxOut.Clear(); }
    }
}
