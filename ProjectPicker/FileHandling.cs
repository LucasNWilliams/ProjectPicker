namespace ProjectPicker;

public static class FileHandling
{
    public static List<string> TryReadAllLines(string filePath, List<string>? defaultValue = null)
    {
        if (File.Exists(filePath))
        {
            return File.ReadAllLines(filePath).ToList();
        }

        List<string> splitFilePath = filePath.Split("/").ToList();
        splitFilePath.RemoveAt(splitFilePath.Count - 1);
        var pathToFile = string.Join("/", splitFilePath);
        

        Console.WriteLine($"Could not find file: {filePath}");
        Console.WriteLine($"Creating {filePath}...");
    
        if (!Directory.Exists(pathToFile))
        {
            Directory.CreateDirectory(pathToFile);
        }
    
        using (File.Create(filePath)) {}

        return defaultValue ?? [];
    }
}