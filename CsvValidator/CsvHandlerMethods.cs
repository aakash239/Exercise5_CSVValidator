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

    static bool ColumnCountMatches(string[] values, Type classType)
    {
        return values.Length == classType.GetProperties().Length;
    }

    static bool IsHeaderRow(string[] values, Type classType)
    {
        var remainingProperties = classType.GetProperties()
            .Select(p => p.Name)
            .ToList();

        foreach (var value in values)
        {
            string? match = remainingProperties.FirstOrDefault(
                p => p.Equals(value, StringComparison.OrdinalIgnoreCase));

            if (match == null)
            {
                return false; // this column doesn't match any *unclaimed* property
            }

            remainingProperties.Remove(match);  
        }

        return true;
    }
}