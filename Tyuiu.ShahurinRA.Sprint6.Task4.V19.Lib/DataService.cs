using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task4.V19.Lib;
public class DataService : ISprint6Task4V19
{
    public double[] GetMassFunction(int startValue, int stopValue)
    {
        var result = new double[stopValue - startValue + 1];
        for (int x = startValue; x <= stopValue; x++)
        {
            double denominator = Math.Sin(x) - 2;
            double value = Math.Abs(denominator) < 1e-12 ? 0 : (5.0 * x + 2.5) / denominator + 2;
            result[x - startValue] = Math.Round(value, 2);
        }
        return result;
    }
}
