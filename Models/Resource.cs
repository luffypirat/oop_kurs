using System.Text.Json.Serialization;

namespace oop_kurs.Models;

public struct Resource
{
    public ResourceType Type { get; init; }

    public int Amount { get; private set; }
    
    public void Increase(int value)
    {
        Amount += value;
    }
    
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