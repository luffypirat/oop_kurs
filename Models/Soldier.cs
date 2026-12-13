using System.Text.Json.Serialization;

namespace oop_kurs.Models;

/// <summary>Боец фракции: рядовой участник; ветеран получает бонус к силе.</summary>
public class Soldier : FactionMember
{
    /// <summary>Является ли боец ветераном.</summary>
    public bool IsVeteran { get; init; }

    public override string RoleName => "Боец";

    [JsonConstructor]
    public Soldier(
        string name,
        int level,
        CharacterClass characterClass,
        bool isVeteran)
        : base(name, level, characterClass)
    {
        IsVeteran = isVeteran;
    }

    /// <summary>Сила бойца: базовая сила + 20%, если боец — ветеран.</summary>
    public override double CalculatePower()
    {
        var power = base.CalculatePower();
        return IsVeteran ? power * 1.2 : power;
    }
}