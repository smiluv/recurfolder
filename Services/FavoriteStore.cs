using System.IO;
using System.Text.Json;

namespace RecurFolder.Services;

public static class FavoriteStore
{
    public const int MaxCount = 50;

    private static readonly string StorePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RecurFolder",
        "favorites.json");

    public static IReadOnlyList<string> Load()
    {
        try
        {
            if (!File.Exists(StorePath))
                return [];

            var paths = JsonSerializer.Deserialize<List<string>>(File.ReadAllText(StorePath));
            if (paths is null)
                return [];

            var unique = new List<string>();
            foreach (var raw in paths)
            {
                if (!TryNormalize(raw, out var fullPath))
                    continue;
                if (unique.Exists(existing => SamePath(existing, fullPath)))
                    continue;

                unique.Add(fullPath);
                if (unique.Count == MaxCount)
                    break;
            }

            return unique;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return [];
        }
    }

    public static void Save(IEnumerable<string> paths)
    {
        var directory = Path.GetDirectoryName(StorePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(
            paths.Take(MaxCount).ToList(),
            new JsonSerializerOptions { WriteIndented = true });
        var temporary = StorePath + ".tmp";
        File.WriteAllText(temporary, json);
        File.Move(temporary, StorePath, overwrite: true);
    }

    public static bool TryNormalize(string? raw, out string fullPath)
    {
        fullPath = "";
        if (string.IsNullOrWhiteSpace(raw))
            return false;

        try
        {
            var path = Path.GetFullPath(raw.Trim().Trim('"'));
            if (File.Exists(path))
            {
                var parent = Path.GetDirectoryName(path);
                if (string.IsNullOrEmpty(parent))
                    return false;

                path = Path.GetFullPath(parent);
            }

            if (!Path.IsPathRooted(path))
                return false;

            var root = Path.GetPathRoot(path);
            fullPath = root is not null && string.Equals(path, root, StringComparison.OrdinalIgnoreCase)
                ? root
                : Path.TrimEndingDirectorySeparator(path);
            return fullPath.Length > 0;
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException or IOException)
        {
            return false;
        }
    }

    private static bool SamePath(string left, string right)
    {
        return string.Equals(left, right, StringComparison.OrdinalIgnoreCase);
    }
}
