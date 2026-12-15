using System.Text.Json;
using System.Text.Json.Serialization;
using oop_kurs.Models;

namespace oop_kurs.Services;

/// <summary>
/// Позволяет сериализовать/десериализовать наследников абстрактного FactionMember.
/// System.Text.Json по умолчанию не знает, какой конкретный тип (Leader/Officer/Soldier) создать,
/// поэтому мы храним поле-дискриминатор "$type" и по нему восстанавливаем тип.
/// </summary>
public class FactionMemberJsonConverter : JsonConverter<FactionMember>
{
    public override FactionMember? Read(
        ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;

        var typeName = root.GetProperty("$type").GetString()
            ?? throw new JsonException("Не найдено поле $type при чтении участника.");

        return typeName switch
        {
            nameof(Leader) => JsonSerializer.Deserialize<Leader>(root.GetRawText(), options)!,
            nameof(Officer) => JsonSerializer.Deserialize<Officer>(root.GetRawText(), options)!,
            nameof(Soldier) => JsonSerializer.Deserialize<Soldier>(root.GetRawText(), options)!,
            _ => throw new JsonException($"Неизвестный тип участника: {typeName}.")
        };
    }

    public override void Write(
        Utf8JsonWriter writer, FactionMember value, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString("$type", value.GetType().Name);

        var element = JsonSerializer.SerializeToElement(value, value.GetType(), options);
        foreach (var property in element.EnumerateObject())
            property.WriteTo(writer);

        writer.WriteEndObject();
    }
}