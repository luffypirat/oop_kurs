namespace oop_kurs.Models;

/// <summary>Офицер фракции: командует отрядом и получает процентный бонус к силе.</summary>
public class Officer : FactionMember, ISpecialAction
{
    /// Название отряда, которым командует офицер.
    public string SquadName { get; init; }

    public override string RoleName => "Офицер";

    public Officer(string name, int level, CharacterClass @class, string squadName)
        : base(name, level, @class)
    {
        SquadName = squadName;
    }

    /// Сила офицера: базовая сила + 15% за командование отрядом.
    public override double CalculatePower() => base.CalculatePower() * 1.15;

    /// Описание особой способности офицера.
    public string Describe() => $"Командует отрядом «{SquadName}»: +15% к силе.";
}