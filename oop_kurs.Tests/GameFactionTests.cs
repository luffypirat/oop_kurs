using Xunit;
using oop_kurs.Models;

namespace oop_kurs.Tests;

public class GameFactionTests
{
    private static GameFaction CreateFactionWithGold(int gold = 1000)
    {
        var faction = new GameFaction();
        faction.ChangeResource(ResourceType.Gold, gold);
        return faction;
    }

    [Fact]
    public void AddMember_WithoutGold_Throws()
    {
        var faction = new GameFaction();

        Assert.Throws<DomainException>(() => faction.AddMember(new Soldier("Брон", 4, CharacterClass.Archer, false)));
    }

    [Fact]
    public void AddMember_SecondLeader_Throws()
    {
        var faction = CreateFactionWithGold();
        faction.AddMember(new Leader("Артур", 10, CharacterClass.Warrior, 5));

        Assert.Throws<DomainException>(() => faction.AddMember(new Leader("Второй", 10, CharacterClass.Warrior, 5)));
    }

    [Fact]
    public void AddMember_DeductsHireCost()
    {
        var faction = CreateFactionWithGold(500);
        faction.AddMember(new Soldier("Брон", 4, CharacterClass.Archer, false));

        Assert.Equal(400, faction.GetResource(ResourceType.Gold));
    }

    [Fact]
    public void RemoveMember_LastLeader_Throws()
    {
        var faction = CreateFactionWithGold();
        var leader = new Leader("Артур", 10, CharacterClass.Warrior, 5);
        faction.AddMember(leader);

        Assert.Throws<DomainException>(() => faction.RemoveMember(leader.Id));
    }

    [Fact]
    public void RemoveMember_NonLeader_Succeeds()
    {
        var faction = CreateFactionWithGold();
        faction.AddMember(new Leader("Артур", 10, CharacterClass.Warrior, 5));
        var soldier = new Soldier("Брон", 4, CharacterClass.Archer, false);
        faction.AddMember(soldier);

        faction.RemoveMember(soldier.Id);

        Assert.Single(faction.Members);
    }

    [Fact]
    public void LevelUpMember_IncreasesLevel_AndDeductsGold()
    {
        var faction = CreateFactionWithGold(1000);
        var soldier = new Soldier("Брон", 4, CharacterClass.Archer, false);
        faction.AddMember(soldier);   // -100 → 900

        faction.LevelUpMember(soldier.Id);   // 50 * 4 = 200 → 700

        Assert.Equal(5, soldier.Level);
        Assert.Equal(700, faction.GetResource(ResourceType.Gold));
    }

    [Fact]
    public void LevelUpMember_AtMaxLevel_Throws()
    {
        var faction = CreateFactionWithGold(100000);
        var leader = new Leader("Артур", 100, CharacterClass.Warrior, 5);
        faction.AddMember(leader);

        Assert.Throws<DomainException>(() => faction.LevelUpMember(leader.Id));
    }

    [Fact]
    public void RunMission_Victory_AddsReward()
    {
        var faction = CreateFactionWithGold(1000);
        var leader = new Leader("Артур", 20, CharacterClass.Warrior, 5);
        faction.AddMember(leader);
        var mission = new Mission("Оборона", "Описание", 1, new Resource(ResourceType.Gold, 200));
        faction.AddMission(mission);
        mission.Assign(leader.Id);
        mission.Start();

        var result = faction.RunMission(mission.Id);

        Assert.True(result.Victory);
        Assert.Equal(MissionStatus.Completed, mission.Status);
        Assert.Equal(1100, faction.GetResource(ResourceType.Gold));   // 1000 - 100(найм) + 200(награда)
    }

    [Fact]
    public void RunMission_Defeat_NoReward()
    {
        var faction = CreateFactionWithGold(1000);
        var soldier = new Soldier("Брон", 1, CharacterClass.Archer, true);
        faction.AddMember(soldier);   // -100 → 900
        var mission = new Mission("Штурм", "Описание", 10, new Resource(ResourceType.Gold, 500));
        faction.AddMission(mission);
        mission.Assign(soldier.Id);
        mission.Start();

        var result = faction.RunMission(mission.Id);

        Assert.False(result.Victory);
        Assert.Equal(MissionStatus.Failed, mission.Status);
        Assert.Equal(900, faction.GetResource(ResourceType.Gold));
    }

    [Fact]
    public void GetLeaders_ReturnsOnlyLeaders()
    {
        var faction = CreateFactionWithGold();
        faction.AddMember(new Leader("Артур", 10, CharacterClass.Warrior, 1));
        faction.AddMember(new Officer("Гвен", 8, CharacterClass.Mage, "Отряд"));
        faction.AddMember(new Soldier("Брон", 5, CharacterClass.Archer, false));

        var leaders = faction.GetLeaders();

        Assert.Single(leaders);
        Assert.Equal("Артур", leaders[0].Name);
    }

    [Fact]
    public void TotalPower_IsPositive()
    {
        var faction = CreateFactionWithGold();
        faction.AddMember(new Leader("Артур", 10, CharacterClass.Warrior, 5));

        Assert.True(faction.TotalPower() > 10);
    }
}