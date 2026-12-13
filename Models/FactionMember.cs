namespace oop_kurs.Models;

/// <summary>Базовый класс участника фракции. Общая часть лидера, офицера и бойца.</summary>
public abstract class FactionMember
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; private set; }
    public int Level { get; private set; }
    public CharacterClass Class { get; init; }
    public DateTime JoinDate { get; init; } = DateTime.Now;    
    public abstract string RoleName { get; }
    

    public FactionMember(string name, int level, CharacterClass characterClass)
    {
        Name = (string.IsNullOrWhiteSpace(name) || name.Length < 2 || name.Length > 50)
            ? throw new DomainException("Неверное имя члена фракции.")
            : name;
        Level = level is < 1 or > 100 ? throw new DomainException("Уровень должен быть от 1 до 100.") : level;
        Class = characterClass;
        
    }
    public virtual double CalculatePower()
    {
        double k = Class switch
        {
            CharacterClass.Warrior => 1.2,
            CharacterClass.Mage    => 1.5,
            CharacterClass.Archer  => 1.3,
            CharacterClass.Healer  => 1.1,
            _ => 1.0
        };
        return Level * k;
    }   
}