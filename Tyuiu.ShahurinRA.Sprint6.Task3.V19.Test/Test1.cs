using Tyuiu.ShahurinRA.Sprint6.Task3.V19.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task3.V19.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
int[,] input = { {4,32,-20,27,21}, {17,15,-1,-2,-1}, {-3,18,12,-10,29}, {7,-15,2,-8,12}, {-10,25,5,27,21} };
        int[,] result = new DataService().Calculate(input);
        CollectionAssert.AreEqual(new[] { -1, 12, 21, 21, 29 }, Enumerable.Range(0, 5).Select(r => result[r, 4]).ToArray());
        CollectionAssert.AreEqual(new[] { 4, 17, -3, 7, -10 }, Enumerable.Range(0, 5).Select(r => result[r, 0]).ToArray());
    }
}
