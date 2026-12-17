using Tyuiu.ShahurinRA.Sprint6.Task2.V2.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task2.V2.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
CollectionAssert.AreEqual(new double[] { 6.49, -9.88, -12.26, -4.6, 0.52, 4.0, -0.75, 4.55, 12.23, 9.86, -6.5 }, new DataService().GetMassFunction(-5, 5));
    }
}
