using System.Text.Json.Serialization;

namespace oop_kurs.Models;

/// <summary>Игровая миссия с жизненным циклом: доступна → активна → выполнена/провалена.</summary>
public class Mission
{
    /// <summary>Уникальный идентификатор миссии.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Название миссии.</summary>
    public string Title { get; private set; }

    /// <summary>Описание миссии.</summary>
    public string Description { get; private set; }

    /// <summary>Сложность миссии (1–10).</summary>
    public int Difficulty { get; private set; }

    /// <summary>Награда за выполнение: тип ресурса и количество.</summary>
    public Resource Reward { get; private set; }

    /// <summary>Текущее состояние. Меняется только через методы Start/Complete/Fail.</summary>
    public MissionStatus Status { get; private set; } = MissionStatus.Available;

    /// <summary>Идентификаторы назначенных на миссию участников.</summary>
    public List<Guid> AssignedMemberIds { get; } = new();

    [JsonConstructor]
    public Mission(
        string title,
        string description,
        int difficulty,
        Resource reward,
        MissionStatus status = MissionStatus.Available)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("У миссии должно быть название.");
        if (difficulty is < 1 or > 10)
            throw new DomainException("Сложность миссии от 1 до 10.");

        Title = title;
        Description = description;
        Difficulty = difficulty;
        Reward = reward;
        Status = status;
    }

    /// <summary>Обновляет описание, сложность и награду (статус и назначения сохраняются).</summary>
    public void Edit(string title, string description, int difficulty, Resource reward)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("У миссии должно быть название.");
        if (difficulty is < 1 or > 10)
            throw new DomainException("Сложность миссии от 1 до 10.");

        Title = title;
        Description = description;
        Difficulty = difficulty;
        Reward = reward;
    }

    /// <summary>Назначает участника. Повторное назначение запрещено.</summary>
    public void Assign(Guid memberId)
    {
        if (AssignedMemberIds.Contains(memberId))
            throw new DomainException("Участник уже назначен на миссию.");
        AssignedMemberIds.Add(memberId);
    }

    /// <summary>Переводит миссию из состояния «доступна» в «активна».</summary>
    public void Start()
    {
        if (Status != MissionStatus.Available)
            throw new DomainException("Начать можно только доступную миссию.");
        Status = MissionStatus.Active;
    }

    /// <summary>Завершает активную миссию (успех).</summary>
    public void Complete()
    {
        if (Status != MissionStatus.Active)
            throw new DomainException("Завершить можно только начатую миссию.");
        Status = MissionStatus.Completed;
    }

    /// <summary>Проваливает активную миссию.</summary>
    public void Fail()
    {
        if (Status != MissionStatus.Active)
            throw new DomainException("Провалить можно только активную миссию.");
        Status = MissionStatus.Failed;
    }
}