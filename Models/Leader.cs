namespace oop_kurs.Models;

/// Лидер фракции: усиленная сила за счёт бонуса лидерства.
public class Leader : FactionMember, ISpecialAction
{
    /// Бонус лидерства, добавляемый к силе.
    public int LeadershipBonus { get; init; }

    public override string RoleName => "Лидер";

    public Leader(string name, int level, CharacterClass @class, int leadershipBonus)
        : base(name, level, @class)
    {
        LeadershipBonus = leadershipBonus;
    }

    /// >Сила лидера: базовая сила + бонус лидерства.
    public override double CalculatePower() => base.CalculatePower() + LeadershipBonus;

    /// >Описание особой способности лидера
    public string Describe() => $"Бонус лидерства +{LeadershipBonus}: усиливает силу всей фракции.";
}