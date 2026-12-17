using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task1.V5.Lib;
public class DataService : ISprint6Task1V5
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        var result = new double[stopValue - startValue + 1];
        for (int x = startValue; x <= stopValue; x++)
        {
            double value = Math.Sin(x) + Math.Cos(2 * x) / 2.0 - 1.5 * x;
            result[x - startValue] = Math.Round(value, 2);
        }
        return result;
    }
}
