namespace oop_kurs.Models;

/// <summary>
/// Игровая фракция — корневой агрегат системы.
/// Хранит участников, миссии и ресурсы, а также правила их взаимодействия.
/// </summary>
public class GameFaction
{
    /// <summary>Название фракции.</summary>
    public string Name { get; init; } = "";

    /// <summary>Описание фракции.</summary>
    public string Description { get; init; } = "";

    /// <summary>Участники фракции (лидеры, офицеры, бойцы).</summary>
    public List<FactionMember> Members { get; } = new();

    /// <summary>Миссии фракции.</summary>
    public List<Mission> Missions { get; } = new();

    /// <summary>Запасы ресурсов: тип ресурса → количество.</summary>
    public Dictionary<ResourceType, int> Resources { get; } = new();

    // --- Участники ---

    /// <summary>Добавляет нового участника во фракцию.</summary>
    public void AddMember(FactionMember member) => Members.Add(member);

    /// <summary>
    /// Удаляет участника. Единственного лидера удалить нельзя.
    /// </summary>
    public void RemoveMember(Guid id)
    {
        var member = Members.FirstOrDefault(m => m.Id == id)
            ?? throw new DomainException("Участник не найден.");

        if (member is Leader && Members.Count(m => m is Leader) == 1)
            throw new DomainException("Нельзя удалить единственного лидера фракции.");

        Members.Remove(member);
    }

    /// <summary>
    /// Заменяет участника новыми данными (сохраняя его идентификатор).
    /// Фракция всегда должна оставаться хотя бы с одним лидером.
    /// </summary>
    public void ReplaceMember(FactionMember updated)
    {
        var index = Members.FindIndex(m => m.Id == updated.Id);
        if (index == -1)
            throw new DomainException("Участник не найден.");

        var othersHaveLeader = Members.Where((m, i) => i != index).Any(m => m is Leader);
        if (!othersHaveLeader && updated is not Leader)
            throw new DomainException("Во фракции должен остаться хотя бы один лидер.");

        Members[index] = updated;
    }

    // --- Миссии ---

    /// <summary>Добавляет новую миссию.</summary>
    public void AddMission(Mission mission) => Missions.Add(mission);

    /// <summary>Удаляет миссию по идентификатору.</summary>
    public void RemoveMission(Guid id)
    {
        var mission = Missions.FirstOrDefault(m => m.Id == id)
            ?? throw new DomainException("Миссия не найдена.");
        Missions.Remove(mission);
    }

    /// <summary>Переводит миссию в состояние «активна».</summary>
    public void StartMission(Guid missionId)
    {
        var mission = Missions.FirstOrDefault(m => m.Id == missionId)
            ?? throw new DomainException("Миссия не найдена.");
        mission.Start();
    }

    /// <summary>Обновляет текстовые данные миссии (заголовок, описание, сложность, награду).</summary>
    public void EditMission(Guid id, string title, string description, int difficulty, Resource reward)
    {
        var mission = Missions.FirstOrDefault(m => m.Id == id)
            ?? throw new DomainException("Миссия не найдена.");

        mission.Edit(title, description, difficulty, reward);
    }

    /// <summary>Назначает участника на миссию.</summary>
    public void AssignMemberToMission(Guid memberId, Guid missionId)
    {
        var mission = Missions.FirstOrDefault(m => m.Id == missionId)
            ?? throw new DomainException("Миссия не найдена.");

        if (!Members.Any(m => m.Id == memberId))
            throw new DomainException("Участник не найден.");

        mission.Assign(memberId);
    }

    /// <summary>Завершает миссию и переводит её награду в ресурсы фракции.</summary>
    public void CompleteMission(Guid missionId)
    {
        var mission = Missions.FirstOrDefault(m => m.Id == missionId)
            ?? throw new DomainException("Миссия не найдена.");

        mission.Complete();
        ChangeResource(mission.Reward.Type, mission.Reward.Amount);
    }

    // --- Ресурсы ---

    /// <summary>Возвращает количество ресурса указанного типа (0, если ресурса нет).</summary>
    public int GetResource(ResourceType type)
        => Resources.TryGetValue(type, out var amount) ? amount : 0;

    /// <summary>
    /// Изменяет количество ресурса на величину delta (может быть отрицательной).
    /// Не позволяет запасам уйти в минус.
    /// </summary>
    public void ChangeResource(ResourceType type, int delta)
    {
        var current = GetResource(type);
        if (current + delta < 0)
            throw new DomainException("Недостаточно ресурса.");

        Resources[type] = current + delta;
    }

    // --- Сводные показатели ---

    /// <summary>Суммарная сила всех участников фракции.</summary>
    public double TotalPower() => Members.Sum(m => m.CalculatePower());
}