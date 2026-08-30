namespace CsvValidator;

partial class Program
{
    const int ExpectedArgumentCount = 1;
    const string CsvFileExtension = "csv";
    static void ValidateConsoleArgs(string[]? args)
    {   
        ValidateArgumentCount(args, ExpectedArgumentCount);

        string filePath = args![0];  // checked if args have expected count of members and then access it'
        ValidateFileExtension(filePath, CsvFileExtension);
        ValidateFileExists(filePath);
        
    }
    static void ValidateArgumentCount(object[]? args, int expectedCount)
    {
        if(args == null || args.Length != expectedCount)
        {
            throw new ArgumentException("Usage: dotnet run -- <DataFile.csv>");
        }
    }
    static void ValidateFileExtension(string filePath, string expectedExtension)
    {
        string actualExtension = Path.GetExtension(filePath).TrimStart('.');
        if(!actualExtension.Equals(expectedExtension, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException($"Error: expected a .{expectedExtension} file but got -> {filePath}");
        }
    }
    static void ValidateFileExists(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new ArgumentException($"Error: file not found -> {filePath}");
        }
    }
}