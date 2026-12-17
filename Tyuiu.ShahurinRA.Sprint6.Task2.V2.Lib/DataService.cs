using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task2.V2.Lib;
public class DataService : ISprint6Task2V2
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        var result = new double[stopValue - startValue + 1];
        for (int x = startValue; x <= stopValue; x++)
        {
            double denominator = 3 * x + 0.5;
            double value = Math.Abs(denominator) < 1e-12 ? 0 : Math.Sin(x) + 2.0 / denominator - 2 * Math.Cos(x) * 2 * x;
            result[x - startValue] = Math.Round(value, 2);
        }
        return result;
    }
}
