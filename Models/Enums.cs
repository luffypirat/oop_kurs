namespace oop_kurs.Models;

/// <summary>Класс героя: влияет на расчёт его силы.</summary>
public enum CharacterClass { Warrior, Mage, Archer, Healer }

/// <summary>Состояние миссии в её жизненном цикле.</summary>
public enum MissionStatus { Available, Active, Completed, Failed }

/// <summary>Тип ресурса, хранимого фракцией.</summary>
public enum ResourceType { Gold, Wood, Stone, Food }