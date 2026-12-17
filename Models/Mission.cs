using System.Text.Json.Serialization;

namespace oop_kurs.Models;

/// Игровая миссия с жизненным циклом: доступна → активна → выполнена/провалена
public class Mission
{
    /// Уникальный идентификатор миссии.
    public Guid Id { get; init; } = Guid.NewGuid();

    /// Название миссии.
    public string Title { get; private set; }

    /// Описание миссии.
    public string Description { get; private set; }

    /// Сложность миссии (1–10).
    public int Difficulty { get; private set; }

    /// Награда за выполнение: тип ресурса и количество.
    public Resource Reward { get; private set; }

    /// Текущее состояние. Меняется только через методы Start/Complete/Fail.
    public MissionStatus Status { get; private set; } = MissionStatus.Available;

    /// Идентификаторы назначенных на миссию участников.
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

    /// Обновляет описание, сложность и награду (статус и назначения сохраняются).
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

    /// Назначает участника. Повторное назначение запрещено.
    public void Assign(Guid memberId)
    {
        if (AssignedMemberIds.Contains(memberId))
            throw new DomainException("Участник уже назначен на миссию.");
        AssignedMemberIds.Add(memberId);
    }

    /// Переводит миссию из состояния «доступна» в «активна».
    public void Start()
    {
        if (Status != MissionStatus.Available)
            throw new DomainException("Начать можно только доступную миссию.");
        Status = MissionStatus.Active;
    }

    /// Завершает активную миссию (успех).
    public void Complete()
    {
        if (Status != MissionStatus.Active)
            throw new DomainException("Завершить можно только начатую миссию.");
        Status = MissionStatus.Completed;
    }

    /// Проваливает активную миссию.
    public void Fail()
    {
        if (Status != MissionStatus.Active)
            throw new DomainException("Провалить можно только активную миссию.");
        Status = MissionStatus.Failed;
    }
}