using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task7.V27.Lib;
public class DataService : ISprint6Task7V27
{
    public int[,] GetMatrix(string filePath)
    {
        return ReplaceFifthRowNegatives(LoadMatrix(filePath));
    }

    public int[,] LoadMatrix(string filePath)
    {
        int[][] rows = File.ReadAllLines(filePath)
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(value => int.Parse(value.Trim(), CultureInfo.InvariantCulture)).ToArray())
            .ToArray();
        if (rows.Length == 0 || rows.Any(row => row.Length != rows[0].Length)) throw new FormatException("CSV матрица должна быть прямоугольной.");
        var matrix = new int[rows.Length, rows[0].Length];
        for (int r = 0; r < rows.Length; r++) for (int c = 0; c < rows[r].Length; c++) matrix[r, c] = rows[r][c];
        return matrix;
    }

    public int[,] ReplaceFifthRowNegatives(int[,] matrix)
    {
        if (matrix.GetLength(0) < 5) throw new ArgumentException("В матрице должно быть не менее пяти строк.");
        var result = (int[,])matrix.Clone();
        for (int c = 0; c < result.GetLength(1); c++) if (result[4, c] < 0) result[4, c] = -1;
        return result;
    }
}

