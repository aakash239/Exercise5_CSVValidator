namespace CsvValidator;

partial class Program
{
    static bool AreConsoleArgsValid(string[] args)
    {
        if (args.Length != ExpectedArgumentCount)
        {
            Console.WriteLine("Usage: dotnet run -- <DataFile.csv>");
            return false;
        }

        return IsFileValid(args[0], CsvFileExtension);
    }

    static bool IsFileValid(string filePath, string expectedExtension)
    {
        if (!IsExtensionValid(filePath, expectedExtension))
        {
            Console.WriteLine($"Error: expected a .{expectedExtension} file but got -> {filePath}");
            return false;
        }

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Error: file not found -> {filePath}");
            return false;
        }

        return true;
    }

    static bool IsExtensionValid(string filePath, string expectedExtension)
    {
        string actualExtension = Path.GetExtension(filePath).TrimStart('.');
        return actualExtension == expectedExtension;
    }
}