using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task3.V19.Lib;
public class DataService : ISprint6Task3V19
{
    public int[,] Calculate(int[,] matrix)
    {
        int rows = matrix.GetLength(0), columns = matrix.GetLength(1);
        if (columns < 5) throw new ArgumentException("В матрице должно быть не менее пяти столбцов.");
        var result = (int[,])matrix.Clone();
        int[] orderedValues = Enumerable.Range(0, rows).Select(row => matrix[row, 4]).OrderBy(value => value).ToArray();
        for (int row = 0; row < rows; row++) result[row, 4] = orderedValues[row];
        return result;
    }
}
