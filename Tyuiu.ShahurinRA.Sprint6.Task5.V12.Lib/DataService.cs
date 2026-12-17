using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task5.V12.Lib;
public class DataService : ISprint6Task5V12
{
    public double[] LoadFromDataFile(string filePath)
    {
        var values = new List<double>();
        var ru = CultureInfo.GetCultureInfo("ru-RU");
        foreach (string line in File.ReadAllLines(filePath))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            if (!double.TryParse(line.Trim(), NumberStyles.Float, ru, out double value) && !double.TryParse(line.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                throw new FormatException("Файл содержит некорректное число: " + line);
            if (Math.Abs(value / 5.0 - Math.Round(value / 5.0)) > 1e-9) values.Add(Math.Round(value, 3));
        }
        return values.ToArray();
    }
}

