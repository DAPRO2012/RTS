using System;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

public class SavedStorage
{
    private readonly Path _path;
    public Path Path => _path;

    public SavedStorage(Path path)
    {
        _path = path.ToAbsolute();
        _path.CreateDirectory();
    }

    public Path GetDataFile(Identifier id) =>
        id.WithSuffix(".dat").ResolveAgainst(_path);

    public JsonNode ReadJsonFromDisk(Path file)
    {
        Path path = file.ResolveAgainst(_path);
        using FileStream fileStream = File.OpenRead(path.GetPath());
        return JsonNode.Parse(fileStream);
    }
    public DataResult<T> ReadCodecFromDisk<T>(Path file, Codec<T> codec) => codec.Decode(ReadJsonFromDisk(file));

    public void WriteJsonToDisk(Path file, JsonNode node)
    {
        Path path = file.ResolveAgainst(_path);
        string directory = System.IO.Path.GetDirectoryName(path.GetPath())
            ?? throw new InvalidOperationException($"Save path has no parent directory: {path}");
        Directory.CreateDirectory(directory);

        string temporaryPath = System.IO.Path.Combine(
            directory,
            $".{System.IO.Path.GetFileName(path.GetPath())}.{Guid.NewGuid():N}.tmp");
        try
        {
            File.WriteAllText(temporaryPath, node.ToJsonString());
            File.Move(temporaryPath, path.GetPath(), overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }
    public void WriteCodecToDisk<T>(Path file, T obj, Codec<T> codec)
    {
        DataResult<JsonNode> result = codec.Encode(obj);
        if (result is DataResult<JsonNode>.Error<JsonNode> err)
            throw new Exception(err.Message);
        else
            WriteJsonToDisk(file, result.Result().GetValue());
    }
}