using System.Text.Json.Serialization;

namespace oop_kurs.Models;

/// <summary>Единица ресурса: сочетание типа и количества.</summary>
public struct Resource
{
    public ResourceType Type { get; init; }

    public int Amount { get; private set; }

    /// <summary>Пополняет ресурс.</summary>
    public void Increase(int value)
    {
        Amount += value;
    }

    /// <summary>Списывает ресурс, не позволяя количеству стать отрицательным.</summary>
    public void Decrease(int value)
    {
        if (Amount - value < 0)
            throw new DomainException("Ресурса нет!");
        Amount -= value;
    }

    [JsonConstructor]
    public Resource(ResourceType type, int amount)
    {
        if (amount < 0)
            throw new DomainException("Ресурс не может быть отрицательным!");
        Type = type;
        Amount = amount;
    }
}