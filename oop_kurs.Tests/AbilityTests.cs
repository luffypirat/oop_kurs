using Xunit;
using oop_kurs.Models;

namespace oop_kurs.Tests;

public class AbilityTests
{
    [Fact]
    public void EveryRole_DescribesItsAbility()
    {
        var leader = new Leader("Артур", 10, CharacterClass.Warrior, 5);
        var officer = new Officer("Гвен", 8, CharacterClass.Mage, "Отряд");
        var soldier = new Soldier("Брон", 5, CharacterClass.Archer, true);

        Assert.False(string.IsNullOrWhiteSpace(((ISpecialAction)leader).Describe()));
        Assert.False(string.IsNullOrWhiteSpace(((ISpecialAction)officer).Describe()));
        Assert.False(string.IsNullOrWhiteSpace(((ISpecialAction)soldier).Describe()));
    }
}