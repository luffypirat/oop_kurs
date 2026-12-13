using System.Text.Json.Serialization;

namespace oop_kurs.Models;

/// <summary>Офицер фракции: командует отрядом и получает процентный бонус к силе.</summary>
public class Officer : FactionMember
{
    /// <summary>Название отряда, которым командует офицер.</summary>
    public string SquadName { get; init; }

    public override string RoleName => "Офицер";

    [JsonConstructor]
    public Officer(
        string name,
        int level,
        CharacterClass characterClass,
        string squadName)
        : base(name, level, characterClass)
    {
        SquadName = squadName;
    }

    /// <summary>Сила офицера: базовая сила + 15% за командование отрядом.</summary>
    public override double CalculatePower() => base.CalculatePower() * 1.15;
}