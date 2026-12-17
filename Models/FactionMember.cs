namespace oop_kurs.Models;

/// Базовый класс участника фракции. Общая часть лидера, офицера и бойца.
public abstract class FactionMember
{
    /// Уникальный идентификатор участника.
    public Guid Id { get; init; } = Guid.NewGuid();

    /// Имя участника.
    public string Name { get; private set; }

    /// Уровень участника (1–100).
    public int Level { get; private set; }

    /// Класс героя (Воин, Маг, Лучник или Лекарь).
    public CharacterClass Class { get; init; }

    /// Дата вступления во фракцию.
    public DateTime JoinDate { get; init; } = DateTime.Now;

    /// Название роли — задаётся каждым наследником
    public abstract string RoleName { get; }

    public FactionMember(string name, int level, CharacterClass @class)
    {
        Name = string.IsNullOrWhiteSpace(name) || name.Length is < 2 or > 50
            ? throw new DomainException("Неверное имя члена фракции.")
            : name;

        Level = level is < 1 or > 100
            ? throw new DomainException("Уровень должен быть от 1 до 100.")
            : level;

        Class = @class;
    }

    /// 
    /// Коэффициент силы по классу героя.
    /// Модификатор protected: виден наследникам, но скрыт от внешнего кода.
    /// 
    protected double ClassCoefficient => Class switch
    {
        CharacterClass.Warrior => 1.2,
        CharacterClass.Mage => 1.5,
        CharacterClass.Archer => 1.3,
        CharacterClass.Healer => 1.1,
        _ => 1.0
    };

    /// Сила героя: уровень, умноженный на коэффициент класса. Наследники уточняют формулу.
    public virtual double CalculatePower() => Level * ClassCoefficient;

    /// Повышает уровень на 1. Максимальный уровень — 100
    public void LevelUp()
    {
        if (Level >= 100)
            throw new DomainException("Достигнут максимальный уровень (100).");

        Level++;
    }
}