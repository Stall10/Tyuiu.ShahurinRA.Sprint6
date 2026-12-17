using Tyuiu.ShahurinRA.Sprint6.Task0.V2.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task0.V2.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
Assert.AreEqual(6.425, new DataService().Calculate(3), 0.001);
    }
}
