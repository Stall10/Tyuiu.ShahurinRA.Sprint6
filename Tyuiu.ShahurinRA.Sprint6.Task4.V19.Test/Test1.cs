using Tyuiu.ShahurinRA.Sprint6.Task4.V19.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task4.V19.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
double[] result = new DataService().GetMassFunction(-5, 5);
        Assert.AreEqual(11, result.Length);
        Assert.AreEqual(0.75, result[5]);
    }
}
