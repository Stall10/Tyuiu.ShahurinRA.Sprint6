using Tyuiu.ShahurinRA.Sprint6.Task7.V27.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task7.V27.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".csv");
        File.WriteAllText(path, "1;-2\n-3;4\n5;6\n7;8\n-9;10");
        int[,] input = new DataService().GetMatrix(path);
        int[,] result = new DataService().ReplaceFifthRowNegatives(input);
        CollectionAssert.AreEqual(new[] { -1, 10 }, new[] { result[4,0], result[4,1] });
        File.Delete(path);
    }
}
