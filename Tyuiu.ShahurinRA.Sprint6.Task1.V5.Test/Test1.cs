using Tyuiu.ShahurinRA.Sprint6.Task1.V5.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task1.V5.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
CollectionAssert.AreEqual(new double[] { 8.04, 6.68, 4.84, 1.76, 0.45, 0.5, -0.87, -2.42, -3.88, -6.83, -8.88 }, new DataService().GetMassFunction(-5, 5));
    }
}
