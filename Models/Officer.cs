namespace oop_kurs.Models;

/// <summary>Офицер фракции: командует отрядом и получает процентный бонус к силе.</summary>
public class Officer : FactionMember, ISpecialAction
{
    /// <summary>Название отряда, которым командует офицер.</summary>
    public string SquadName { get; init; }

    public override string RoleName => "Офицер";

    public Officer(string name, int level, CharacterClass @class, string squadName)
        : base(name, level, @class)
    {
        SquadName = squadName;
    }

    /// <summary>Сила офицера: базовая сила + 15% за командование отрядом.</summary>
    public override double CalculatePower() => base.CalculatePower() * 1.15;

    /// <summary>Описание особой способности офицера.</summary>
    public string Describe() => $"Командует отрядом «{SquadName}»: +15% к силе.";
}