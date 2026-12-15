namespace oop_kurs.Models;

/// <summary>Боец фракции: рядовой участник; ветеран получает бонус к силе.</summary>
public class Soldier : FactionMember, ISpecialAction
{
    /// <summary>Является ли боец ветераном.</summary>
    public bool IsVeteran { get; init; }

    public override string RoleName => "Боец";

    public Soldier(string name, int level, CharacterClass @class, bool isVeteran)
        : base(name, level, @class)
    {
        IsVeteran = isVeteran;
    }

    /// <summary>Сила бойца: базовая сила + 20%, если боец — ветеран.</summary>
    public override double CalculatePower()
    {
        var power = base.CalculatePower();
        return IsVeteran ? power * 1.2 : power;
    }

    /// <summary>Описание особой способности бойца.</summary>
    public string Describe() => IsVeteran ? "Ветеран: +20% к силе." : "Рядовой боец.";
}