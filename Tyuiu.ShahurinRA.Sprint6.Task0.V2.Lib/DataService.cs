using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task0.V2.Lib;
public class DataService : ISprint6Task0V2
{
    public double Calculate(int value)
    {
        double radicand = value * value - 2;
        if (radicand < 0) throw new ArgumentOutOfRangeException(nameof(value));
        return Math.Round((2.0 * value * value - 1) / Math.Sqrt(radicand), 3);
    }
}
