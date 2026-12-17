using Tyuiu.ShahurinRA.Sprint6.Task5.V12.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task5.V12.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "10\n-5\n1,23456\n2.5\n-4");
        double[] result = new DataService().LoadFromDataFile(path);
        CollectionAssert.AreEqual(new double[] { 1.235, 2.5, -4 }, result);
        File.Delete(path);
    }
}
