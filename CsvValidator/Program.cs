namespace CsvValidator;

class Program
{
    static readonly int ExpectedArgumentCount = 2;
    static readonly string ClassFileExtension = "cs";
    static readonly string CsvFileExtension = "csv";

    static int Main(string[] args)
    {
        if (!AreConsoleArgsValid(args))
        {
            return 1;
        }

        Console.WriteLine($"Number of arguments received: {args.Length}");
        foreach (var arg in args)
        {
            Console.WriteLine($"  -> {arg}");
        }

        return 0;
    }

    static bool AreConsoleArgsValid(string[] args)
    {
        if (args.Length != ExpectedArgumentCount)
        {
            Console.WriteLine("Usage: dotnet run -- <ClassFile.cs> <DataFile.csv>");
            return false;
        }

        bool classFileValid = IsFileValid(args[0], ClassFileExtension);
        bool csvFileValid = IsFileValid(args[1], CsvFileExtension);

        return classFileValid && csvFileValid;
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