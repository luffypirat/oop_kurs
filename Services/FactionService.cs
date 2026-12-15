using oop_kurs.Models;
using static oop_kurs.Models.FactionDefaults;

namespace oop_kurs.Services;

/// <summary>
/// Бизнес-фасад: публичный API для интерфейса.
/// Управляет фракцией (CRUD участников и миссий, найм, прокачка, походы, ресурсы) и сохраняет изменения.
/// </summary>
public class FactionService
{
    private readonly IRepository<GameFaction> _repository;
    private readonly GameFaction _faction;

    public FactionService(IRepository<GameFaction> repository)
    {
        _repository = repository;

        var loaded = repository.Load();
        if (loaded is null)
        {
            _faction = CreateSeededFaction();
            _repository.Save(_faction);
        }
        else
        {
            _faction = loaded;
        }
    }

    /// <summary>Возвращает текущую фракцию.</summary>
    public GameFaction GetFaction() => _faction;

    // --- Участники ---

    public List<FactionMember> GetMembers() => _faction.Members;

    public void AddMember(FactionMember member)
    {
        _faction.AddMember(member);
        Save();
    }

    public void UpdateMember(FactionMember updated)
    {
        _faction.ReplaceMember(updated);
        Save();
    }

    public void RemoveMember(Guid id)
    {
        _faction.RemoveMember(id);
        Save();
    }

    public void LevelUpMember(Guid id)
    {
        _faction.LevelUpMember(id);
        Save();
    }

    // --- Миссии ---

    public List<Mission> GetMissions() => _faction.Missions;

    public void AddMission(Mission mission)
    {
        _faction.AddMission(mission);
        Save();
    }

    public void StartMission(Guid missionId)
    {
        _faction.StartMission(missionId);
        Save();
    }

    public void EditMission(Guid id, string title, string description, int difficulty, Resource reward)
    {
        _faction.EditMission(id, title, description, difficulty, reward);
        Save();
    }

    public void RemoveMission(Guid id)
    {
        _faction.RemoveMission(id);
        Save();
    }

    public void AssignMemberToMission(Guid memberId, Guid missionId)
    {
        _faction.AssignMemberToMission(memberId, missionId);
        Save();
    }

    /// <summary>Отправляет отряд на миссию и возвращает боевой итог.</summary>
    public MissionResult RunMission(Guid missionId)
    {
        var result = _faction.RunMission(missionId);
        Save();
        return result;
    }

    // --- Ресурсы ---

    public int GetResource(ResourceType type) => _faction.GetResource(type);

    public void ChangeResource(ResourceType type, int delta)
    {
        _faction.ChangeResource(type, delta);
        Save();
    }

    // --- Сводные показатели ---

    public double TotalPower() => _faction.TotalPower();

    private void Save() => _repository.Save(_faction);

    /// <summary>Создаёт стартовую фракцию при первом запуске.</summary>
    private static GameFaction CreateSeededFaction()
    {
        var faction = new GameFaction
        {
            Name = "Железный легион",
            Description = "Орден, защищающий рубежи королевства."
        };

        // Сначала ресурсы — найм участников списывает золото.
        faction.ChangeResource(ResourceType.Gold, StartGold);
        faction.ChangeResource(ResourceType.Wood, StartWood);

        faction.AddMember(new Leader("Артур", 10, CharacterClass.Warrior, 5));
        faction.AddMember(new Officer("Гвен", 7, CharacterClass.Mage, "Разведка"));
        faction.AddMember(new Soldier("Брон", 4, CharacterClass.Archer, true));

        faction.AddMission(new Mission(
            "Оборона форта",
            "Отразить нападение на северный форт.",
            5,
            new Resource(ResourceType.Gold, MissionRewardGold)));

        return faction;
    }
}