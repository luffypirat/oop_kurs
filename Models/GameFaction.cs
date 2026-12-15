using ResourceMap = System.Collections.Generic.Dictionary<oop_kurs.Models.ResourceType, int>;
using static oop_kurs.Models.FactionDefaults;

namespace oop_kurs.Models;

/// <summary>
/// Игровая фракция — корневой агрегат системы.
/// Хранит участников, миссии, ресурсы и журнал событий, а также правила их взаимодействия.
/// </summary>
public class GameFaction
{
    /// <summary>Название фракции.</summary>
    public string Name { get; init; } = "";

    /// <summary>Описание фракции.</summary>
    public string Description { get; init; } = "";

    /// <summary>Участники фракции (лидеры, офицеры, бойцы).</summary>
    public List<FactionMember> Members { get; init; } = new();

    /// <summary>Миссии фракции.</summary>
    public List<Mission> Missions { get; init; } = new();

    /// <summary>Запасы ресурсов: тип ресурса → количество.</summary>
    public ResourceMap Resources { get; init; } = new();

    /// <summary>Журнал событий фракции (хроника).</summary>
    public List<LogEvent> Log { get; init; } = new();

    // --- Участники ---

    /// <summary>Нанимает участника за золото. Второй лидер запрещён.</summary>
    public void AddMember(FactionMember member)
    {
        if (member is Leader && Members.Any(m => m is Leader))
            throw new DomainException("Во фракции уже есть лидер.");

        ChangeResource(ResourceType.Gold, -HireCost);
        Members.Add(member);
        AddLog($"Найнят участник «{member.Name}» ({member.RoleName}) за {HireCost} золота.");
    }

    /// <summary>Удаляет участника. Единственного лидера удалить нельзя.</summary>
    public void RemoveMember(Guid id)
    {
        var member = Members.FirstOrDefault(m => m.Id == id)
            ?? throw new DomainException("Участник не найден.");

        if (member is Leader && Members.Count(m => m is Leader) == 1)
            throw new DomainException("Нельзя удалить единственного лидера фракции.");

        Members.Remove(member);
        AddLog($"Участник «{member.Name}» исключён из фракции.");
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

    /// <summary>Возвращает всех лидеров фракции (преобразование типов через OfType).</summary>
    public List<Leader> GetLeaders() => Members.OfType<Leader>().ToList();

    /// <summary>Повышает уровень участника за золото (цена растёт с уровнем).</summary>
    public void LevelUpMember(Guid id)
    {
        var member = Members.FirstOrDefault(m => m.Id == id)
            ?? throw new DomainException("Участник не найден.");

        if (member.Level >= 100)
            throw new DomainException("Достигнут максимальный уровень (100).");

        var cost = LevelUpBaseCost * member.Level;
        ChangeResource(ResourceType.Gold, -cost);
        member.LevelUp();
        AddLog($"Участник «{member.Name}» повышен до уровня {member.Level} за {cost} золота.");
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

    /// <summary>
    /// Отправляет отряд на активную миссию и вычисляет исход (победа/поражение)
    /// по силе отряда против требуемой силы. Возвращает итог для отображения.
    /// </summary>
    public MissionResult RunMission(Guid missionId)
    {
        var mission = Missions.FirstOrDefault(m => m.Id == missionId)
            ?? throw new DomainException("Миссия не найдена.");

        if (mission.Status != MissionStatus.Active)
            throw new DomainException("Отправить отряд можно только на активную миссию.");

        var squad = Members.Where(m => mission.AssignedMemberIds.Contains(m.Id)).ToList();
        var squadPower = squad.Sum(m => m.CalculatePower());
        var requiredPower = mission.Difficulty * DifficultyPowerFactor;

        if (squadPower >= requiredPower)
        {
            mission.Complete();
            ChangeResource(mission.Reward.Type, mission.Reward.Amount);
            foreach (var member in squad)
            {
                if (member.Level < 100)
                    member.LevelUp();
            }

            AddLog($"Победа в миссии «{mission.Title}» (сила {squadPower:F0} против {requiredPower:F0}). Награда: {mission.Reward.Amount} {mission.Reward.Type}.");
            return new MissionResult(
                true, squadPower, requiredPower, mission.Reward.Amount,
                $"Победа! Отряд силой {squadPower:F0} против {requiredPower:F0}. Награда: {mission.Reward.Amount} {mission.Reward.Type}, участники получили уровень.");
        }

        mission.Fail();
        AddLog($"Поражение в миссии «{mission.Title}» (сила {squadPower:F0} против {requiredPower:F0}).");
        return new MissionResult(
            false, squadPower, requiredPower, 0,
            $"Поражение! Отряд силой {squadPower:F0} против {requiredPower:F0}. Награды нет.");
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

    // --- Сводные показатели и цель ---

    /// <summary>Суммарная сила всех участников фракции.</summary>
    public double TotalPower() => Members.Sum(m => m.CalculatePower());

    /// <summary>Количество выполненных миссий.</summary>
    public int CompletedMissions => Missions.Count(m => m.Status == MissionStatus.Completed);

    /// <summary>Прогресс фракции к цели в процентах (0–100).</summary>
    public int GoalProgress()
    {
        var powerRatio = Math.Min(1.0, TotalPower() / GoalPower);
        var missionRatio = Math.Min(1.0, (double)CompletedMissions / GoalMissions);
        return (int)Math.Round((powerRatio + missionRatio) / 2 * 100);
    }

    /// <summary>Достигнута ли цель фракции.</summary>
    public bool IsGoalAchieved() => TotalPower() >= GoalPower && CompletedMissions >= GoalMissions;

    /// <summary>Добавляет запись в журнал событий.</summary>
    private void AddLog(string text) => Log.Add(new LogEvent(DateTime.Now, text));
}