namespace oop_kurs.Models;

/// 
/// Статические значения и настройки баланса фракции.
/// Подключается через «using static» — демонстрирует статические члены (константы).
/// </summary>
public static class FactionDefaults
{
    /// Стартовое количество золота.</summary>
    public const int StartGold = 500;

    /// Стартовое количество дерева.</summary>
    public const int StartWood = 300;

    /// Награда стартовой миссии (золото).</summary>
    public const int MissionRewardGold = 200;

    /// Стоимость найма нового участника.</summary>
    public const int HireCost = 100;

    /// Базовая стоимость прокачки уровня (умножается на текущий уровень).
    public const int LevelUpBaseCost = 50;

    ///Коэффициент требуемой силы миссии: требуемая сила = сложность × этот коэффициент.
    public const int DifficultyPowerFactor = 6;

    /// Целевая суммарная сила фракции.
    public const int GoalPower = 300;

    /// Целевое число выполненных миссий.
    public const int GoalMissions = 3;
}