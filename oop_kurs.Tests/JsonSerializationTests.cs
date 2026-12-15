using Xunit;
using oop_kurs.Models;
using oop_kurs.Services;

namespace oop_kurs.Tests;

public class JsonSerializationTests
{
    [Fact]
    public void RoundTrip_PreservesFaction()
    {
        var faction = new GameFaction { Name = "Тест", Description = "Описание" };
        faction.ChangeResource(ResourceType.Gold, 1000);
        faction.AddMember(new Leader("Артур", 10, CharacterClass.Warrior, 5));
        faction.AddMember(new Officer("Гвен", 7, CharacterClass.Mage, "Разведка"));
        faction.AddMember(new Soldier("Брон", 4, CharacterClass.Archer, true));
        faction.AddMission(new Mission("Оборона", "Описание", 5, new Resource(ResourceType.Gold, 200)));

        var path = Path.Combine(Path.GetTempPath(), $"faction_{Guid.NewGuid():N}.json");
        var repository = new JsonRepository<GameFaction>(path);

        try
        {
            repository.Save(faction);
            var loaded = repository.Load();

            Assert.NotNull(loaded);
            Assert.Equal("Тест", loaded!.Name);
            Assert.Equal(3, loaded.Members.Count);

            // Полиморфизм: первый — лидер, второй — офицер, у бойца сохранился флаг ветерана.
            Assert.IsType<Leader>(loaded.Members[0]);
            Assert.IsType<Officer>(loaded.Members[1]);
            var soldier = Assert.IsType<Soldier>(loaded.Members[2]);
            Assert.True(soldier.IsVeteran);
            Assert.Equal(CharacterClass.Mage, loaded.Members[1].Class);

            Assert.Single(loaded.Missions);
            Assert.Equal(700, loaded.GetResource(ResourceType.Gold));   // 1000 - 3×100 наём
            Assert.Equal(3, loaded.Log.Count);
        }
        finally
        {
            if (File.Exists(path))
                File.Delete(path);
        }
    }
}