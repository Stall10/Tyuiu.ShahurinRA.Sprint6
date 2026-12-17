using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task3.V19.Lib;
public class DataService : ISprint6Task3V19
{
    public int[,] Calculate(int[,] matrix)
    {
        int rows = matrix.GetLength(0), columns = matrix.GetLength(1);
        if (columns < 5) throw new ArgumentException("В матрице должно быть не менее пяти столбцов.");
        var orderedRows = Enumerable.Range(0, rows)
            .Select(r => Enumerable.Range(0, columns).Select(c => matrix[r, c]).ToArray())
            .OrderBy(row => row[4]).ToArray();
        var result = new int[rows, columns];
        for (int r = 0; r < rows; r++) for (int c = 0; c < columns; c++) result[r, c] = orderedRows[r][c];
        return result;
    }
}
