using System.Text.Json.Serialization;

namespace oop_kurs.Models;

/// <summary>Лидер фракции: усиленная сила за счёт бонуса лидерства.</summary>
public class Leader : FactionMember
{
    /// <summary>Бонус лидерства, добавляемый к силе.</summary>
    public int LeadershipBonus { get; init; }

    public override string RoleName => "Лидер";

    [JsonConstructor]
    public Leader(
        string name,
        int level,
        CharacterClass characterClass,
        int leadershipBonus)
        : base(name, level, characterClass)
    {
        LeadershipBonus = leadershipBonus;
    }

    /// <summary>Сила лидера: базовая сила + бонус лидерства.</summary>
    public override double CalculatePower()
    {
        return base.CalculatePower() + LeadershipBonus;
    }
}