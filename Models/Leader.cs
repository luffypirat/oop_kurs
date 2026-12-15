namespace oop_kurs.Models;

/// <summary>Лидер фракции: усиленная сила за счёт бонуса лидерства.</summary>
public class Leader : FactionMember, ISpecialAction
{
    /// <summary>Бонус лидерства, добавляемый к силе.</summary>
    public int LeadershipBonus { get; init; }

    public override string RoleName => "Лидер";

    public Leader(string name, int level, CharacterClass @class, int leadershipBonus)
        : base(name, level, @class)
    {
        LeadershipBonus = leadershipBonus;
    }

    /// <summary>Сила лидера: базовая сила + бонус лидерства.</summary>
    public override double CalculatePower() => base.CalculatePower() + LeadershipBonus;

    /// <summary>Описание особой способности лидера.</summary>
    public string Describe() => $"Бонус лидерства +{LeadershipBonus}: усиливает силу всей фракции.";
}