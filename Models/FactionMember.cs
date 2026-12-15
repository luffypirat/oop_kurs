namespace oop_kurs.Models;

/// <summary>Базовый класс участника фракции. Общая часть лидера, офицера и бойца.</summary>
public abstract class FactionMember
{
    /// <summary>Уникальный идентификатор участника.</summary>
    public Guid Id { get; init; } = Guid.NewGuid();

    /// <summary>Имя участника.</summary>
    public string Name { get; private set; }

    /// <summary>Уровень участника (1–100).</summary>
    public int Level { get; private set; }

    /// <summary>Класс героя (Воин, Маг, Лучник или Лекарь).</summary>
    public CharacterClass Class { get; init; }

    /// <summary>Дата вступления во фракцию.</summary>
    public DateTime JoinDate { get; init; } = DateTime.Now;

    /// <summary>Название роли — задаётся каждым наследником.</summary>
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

    /// <summary>
    /// Коэффициент силы по классу героя.
    /// Модификатор protected: виден наследникам, но скрыт от внешнего кода.
    /// </summary>
    protected double ClassCoefficient => Class switch
    {
        CharacterClass.Warrior => 1.2,
        CharacterClass.Mage => 1.5,
        CharacterClass.Archer => 1.3,
        CharacterClass.Healer => 1.1,
        _ => 1.0
    };

    /// <summary>Сила героя: уровень, умноженный на коэффициент класса. Наследники уточняют формулу.</summary>
    public virtual double CalculatePower() => Level * ClassCoefficient;

    /// <summary>Повышает уровень на 1. Максимальный уровень — 100.</summary>
    public void LevelUp()
    {
        if (Level >= 100)
            throw new DomainException("Достигнут максимальный уровень (100).");

        Level++;
    }
}