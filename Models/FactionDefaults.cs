namespace oop_kurs.Models;

/// <summary>
/// Статические значения и настройки баланса фракции.
/// Подключается через «using static» — демонстрирует статические члены (константы).
/// </summary>
public static class FactionDefaults
{
    /// <summary>Стартовое количество золота.</summary>
    public const int StartGold = 500;

    /// <summary>Стартовое количество дерева.</summary>
    public const int StartWood = 300;

    /// <summary>Награда стартовой миссии (золото).</summary>
    public const int MissionRewardGold = 200;

    /// <summary>Стоимость найма нового участника.</summary>
    public const int HireCost = 100;

    /// <summary>Базовая стоимость прокачки уровня (умножается на текущий уровень).</summary>
    public const int LevelUpBaseCost = 50;

    /// <summary>Коэффициент требуемой силы миссии: требуемая сила = сложность × этот коэффициент.</summary>
    public const int DifficultyPowerFactor = 6;

    /// <summary>Целевая суммарная сила фракции.</summary>
    public const int GoalPower = 300;

    /// <summary>Целевое число выполненных миссий.</summary>
    public const int GoalMissions = 3;
}