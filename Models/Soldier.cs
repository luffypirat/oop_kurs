namespace oop_kurs.Models;

/// Боец фракции: рядовой участник; ветеран получает бонус к силе.
public class Soldier : FactionMember, ISpecialAction
{
    /// Является ли боец ветераном.
    public bool IsVeteran { get; init; }

    public override string RoleName => "Боец";

    public Soldier(string name, int level, CharacterClass @class, bool isVeteran)
        : base(name, level, @class)
    {
        IsVeteran = isVeteran;
    }

    /// Сила бойца: базовая сила + 20%, если боец — ветеран.
    public override double CalculatePower()
    {
        var power = base.CalculatePower();
        return IsVeteran ? power * 1.2 : power;
    }

    /// Описание особой способности бойца.
    public string Describe() => IsVeteran ? "Ветеран: +20% к силе." : "Рядовой боец.";
}