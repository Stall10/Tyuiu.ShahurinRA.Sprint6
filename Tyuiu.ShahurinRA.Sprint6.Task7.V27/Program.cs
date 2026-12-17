using System.Drawing;
using System.Globalization;
using Tyuiu.ShahurinRA.Sprint6.Task7.V27.Lib;
using System.Windows.Forms;
namespace Tyuiu.ShahurinRA.Sprint6.Task7.V27;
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
    private readonly DataGridView dataGridViewIn = MakeGrid("dataGridViewIn");
    private readonly DataGridView dataGridViewOut = MakeGrid("dataGridViewOut");
    private int[,]? input; private int[,]? output;
    public MainForm()
    {
        Text = "Спринт #6 — Задание 7, вариант 27"; Size = new Size(1100, 600); StartPosition = FormStartPosition.CenterScreen;
        var buttons = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 45 };
        var open = new Button { Text = "Открыть CSV", AutoSize = true }; var transform = new Button { Text = "Заменить отрицательные в строке 5", AutoSize = true }; var save = new Button { Text = "Сохранить результат", AutoSize = true }; buttons.Controls.AddRange(new Control[] { open, transform, save });
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 }; layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50)); layout.Controls.Add(dataGridViewIn,0,0); layout.Controls.Add(dataGridViewOut,1,0);
        open.Click += (_, _) => OpenCsv(); transform.Click += (_, _) => Transform(); save.Click += (_, _) => SaveCsv();
        Controls.Add(layout); Controls.Add(buttons);
    }
    private static DataGridView MakeGrid(string name) => new() { Name=name, Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.DisplayedCells };
    private static void Fill(DataGridView grid,int[,] matrix) { grid.Columns.Clear(); grid.Rows.Clear(); for(int c=0;c<matrix.GetLength(1);c++) grid.Columns.Add("C"+c,(c+1).ToString()); for(int r=0;r<matrix.GetLength(0);r++){var row=new object[matrix.GetLength(1)];for(int c=0;c<row.Length;c++)row[c]=matrix[r,c];grid.Rows.Add(row);} }
    private void OpenCsv() { using var dialog=new OpenFileDialog { Filter="CSV files (*.csv)|*.csv|All files (*.*)|*.*", FileName="InPutDataFileTask7V27.csv" }; if(dialog.ShowDialog(this)==DialogResult.OK){input=new DataService().LoadMatrix(dialog.FileName);output=null;Fill(dataGridViewIn,input);dataGridViewOut.Columns.Clear();dataGridViewOut.Rows.Clear();} }
    private void Transform() { if(input==null){MessageBox.Show(this,"Сначала загрузите CSV-файл.");return;} output=new DataService().ReplaceFifthRowNegatives(input);Fill(dataGridViewOut,output); }
    private void SaveCsv() { if(output==null){MessageBox.Show(this,"Сначала преобразуйте матрицу.");return;} using var dialog=new SaveFileDialog { Filter="CSV files (*.csv)|*.csv", FileName="OutPutFileTask7.csv" }; if(dialog.ShowDialog(this)==DialogResult.OK){var lines=Enumerable.Range(0,output.GetLength(0)).Select(r=>string.Join(";",Enumerable.Range(0,output.GetLength(1)).Select(c=>output[r,c].ToString(CultureInfo.InvariantCulture))));File.WriteAllLines(dialog.FileName,lines);} }
}
