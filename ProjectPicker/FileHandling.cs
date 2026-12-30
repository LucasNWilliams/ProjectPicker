namespace ProjectPicker;

public static class FileHandling
{
    public static List<string> TryReadAllLines(string filePath)
    {
        if (File.Exists(filePath))
        {
            return File.ReadAllLines(filePath).ToList();
        }
       
        Console.WriteLine($"Could not find file: {filePath}");
        Console.WriteLine($"Creating {filePath}...");
    
        if (!Directory.Exists("Saves"))
        {
            Directory.CreateDirectory("Saves");
        }
    
        using (File.Create(filePath)) {}

        return [];
    }
}