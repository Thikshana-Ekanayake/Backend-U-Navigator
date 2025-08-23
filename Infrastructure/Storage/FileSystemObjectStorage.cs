//using System.Text.RegularExpressions;

//namespace u_navigator_backend.Infrastructure.Storage;

//public class FileSystemObjectStorage : IObjectStorage
//{
//    private readonly string _rootPath; // e.g., wwwroot/uploads
//    private readonly string _publicBasePath; // e.g., /uploads

//    public FileSystemObjectStorage(string rootPath, string publicBasePath = "/uploads")
//    {
//        _rootPath = rootPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
//        _publicBasePath = publicBasePath.TrimEnd('/');
//        Directory.CreateDirectory(_rootPath);
//    }

//    public async Task<string> PutAsync(Stream data, string key, string contentType, CancellationToken ct = default)
//    {
//        key = SanitizeKey(key);
//        var fullPath = Path.Combine(_rootPath, key);
//        var dir = Path.GetDirectoryName(fullPath);
//        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir!);

//        using var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write, FileShare.None);
//        await data.CopyToAsync(fs, ct);
//        return key;
//    }

//    public string GetPublicUrl(string key)
//    {
//        key = key.Replace("\\", "/");
//        return $"{_publicBasePath}/{key}".Replace("//", "/");
//    }

//    private static string SanitizeKey(string key)
//    {
//        key = key.Replace("\\", "/");
//        key = Regex.Replace(key, @"\.\.+", "."); // collapse ..
//        key = key.TrimStart('/');
//        // remove invalid filename chars for last segment
//        var parts = key.Split('/', StringSplitOptions.RemoveEmptyEntries);
//        for (int i = 0; i < parts.Length; i++)
//        {
//            foreach (var c in Path.GetInvalidFileNameChars())
//                parts[i] = parts[i].Replace(c, '_');
//        }

//        return string.Join('/', parts);
//    }
//}