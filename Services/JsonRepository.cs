using System.Text.Json;
using System.Text.Json.Serialization;

namespace oop_kurs.Services;

/// <summary>
/// Реализация хранилища: сериализует сущность в JSON-файл и читает её обратно.
/// Наследует обобщённый интерфейс IRepository&lt;T&gt;.
/// </summary>
public class JsonRepository<T> : IRepository<T> where T : class
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonRepository(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions { WriteIndented = true };
        _options.Converters.Add(new JsonStringEnumConverter());
        _options.Converters.Add(new FactionMemberJsonConverter());
    }

    public T? Load()
    {
        if (!File.Exists(_filePath))
            return default;

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<T>(json, _options);
    }

    public void Save(T item)
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(item, _options);
        File.WriteAllText(_filePath, json);
    }
}