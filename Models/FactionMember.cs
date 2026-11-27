namespace oop_kurs.Models;

public abstract class FactionMember
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; private set; }
    public int Level { get; private set; }
    public CharactherClass Class { get; private set; }
    public DateTime JoinDate { get; private set; }
    
    public abstract string RoleName { get; }

    public FactionMember(string name, int level, CharactherClass charactherClass)
    {
        Name = name;
        Level = level;
        Class = charactherClass;
    }
    public virtual double CalculatePower()
    {
        return Level * 1; 
    }
}