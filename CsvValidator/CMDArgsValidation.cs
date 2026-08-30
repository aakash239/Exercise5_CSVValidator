namespace CsvValidator;

partial class Program
{
    static readonly int ExpectedArgumentCount = 1;
    static readonly string CsvFileExtension = "csv";
    static bool AreConsoleArgsValid(string[] args, out string ErrorMessage)
    {
        string filePath = args[0];
        string expectedExtension = CsvFileExtension;

        if (args.Length != ExpectedArgumentCount)
        {
            ErrorMessage = "Usage: dotnet run -- <DataFile.csv>";
            return false;
        }

        if(!IsExtensionValid(filePath, expectedExtension))
        {
            ErrorMessage = $"Error: expected a .{expectedExtension} file but got -> {filePath}";
            return false;
        }

        if (!File.Exists(filePath))
        {
            ErrorMessage = $"Error: file not found -> {filePath}";
            return false;
        }

        ErrorMessage = "";
        return true;
    }

    static bool IsExtensionValid(string filePath, string expectedExtension)
    {
        string actualExtension = Path.GetExtension(filePath).TrimStart('.');
        return actualExtension == expectedExtension;
    }
}