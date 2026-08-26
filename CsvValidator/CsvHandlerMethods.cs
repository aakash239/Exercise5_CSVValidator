namespace CsvValidator;

partial class Program
{
    static string[] SplitCsvLine(string line)
    {
        string[] parts = line.Split(',');

        for (int i = 0; i < parts.Length; i++)
        {
            parts[i] = parts[i].Trim();
        }

        return parts;
    }

    static bool IsHeaderRow(string[] values, Type classType)
    {
        var properties = classType.GetProperties();

        if(values.Length != properties.Length)
        {
            return false; 
        }

        return values.All(value => properties.Any(x => x.Name.Equals(value, StringComparison.OrdinalIgnoreCase)));
    }
}