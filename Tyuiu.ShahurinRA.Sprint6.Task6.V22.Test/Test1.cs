using Tyuiu.ShahurinRA.Sprint6.Task6.V22.Lib;
namespace Tyuiu.ShahurinRA.Sprint6.Task6.V22.Test;
[TestClass]
public sealed class Test1
{
    [TestMethod]
    public void Calculation_ReturnsExpectedResult()
    {
string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        File.WriteAllText(path, "alpha beta\ngamma delta\n");
        Assert.AreEqual("alpha" + Environment.NewLine + "gamma", new DataService().CollectTextFromFile(path));
        File.Delete(path);
    }
}
