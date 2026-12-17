using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.ShahurinRA.Sprint6.Task6.V22.Lib;
public class DataService : ISprint6Task6V22
{
    public string CollectTextFromFile(string filePath)
    {
        string[] words = File.ReadAllLines(filePath)
            .Select(line => line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? string.Empty)
            .ToArray();
        return string.Join(Environment.NewLine, words);
    }
}
