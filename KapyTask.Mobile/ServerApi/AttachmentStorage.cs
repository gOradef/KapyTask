namespace KapyTask.Mobile.ServerApi;

/// <summary>Папка для файлов, загруженных через веб-интерфейс.</summary>
internal static class AttachmentStorage
{
    public static string Root => Path.Combine(FileSystem.AppDataDirectory, "attachments");

    public static async Task<string> SaveAsync(string fileName, Stream content)
    {
        var safeName = Path.GetFileName(fileName);
        foreach (var c in Path.GetInvalidFileNameChars())
            safeName = safeName.Replace(c, '_');
        if (string.IsNullOrWhiteSpace(safeName)) safeName = "file";

        Directory.CreateDirectory(Root);
        var path = Path.Combine(Root, $"{Guid.NewGuid():N}_{safeName}");
        await using var fs = File.Create(path);
        await content.CopyToAsync(fs);
        return path;
    }

    public static bool IsInsideRoot(string? path)
    {
        if (string.IsNullOrWhiteSpace(path)) return false;
        var full = Path.GetFullPath(path);
        var root = Path.GetFullPath(Root) + Path.DirectorySeparatorChar;
        return full.StartsWith(root, StringComparison.Ordinal);
    }
}