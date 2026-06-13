namespace EMS.Utilities;

public static class FileHelper
{
    public static string SaveLines(string folder, string fileName, IEnumerable<string> lines)
    {
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, fileName);
        File.WriteAllLines(path, lines);
        return path;
    }
}
