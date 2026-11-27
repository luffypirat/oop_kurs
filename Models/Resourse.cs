namespace oop_kurs.Models;

public struct Resourse
{
    public ResourceType Type { get; init; }
    
    public int Amount { get; private set; }
    
    public Resourse(ResourceType type, int amount)
    {
        Type = type;
        Amount = amount;
        if (amount < 0)
            throw new DomainException("Ресурс не может быть отрицательным.");
    }
}