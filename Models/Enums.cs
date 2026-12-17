namespace oop_kurs.Models;

/// Класс героя: влияет на расчёт его силы.
public enum CharacterClass { Warrior, Mage, Archer, Healer }

/// Состояние миссии в её жизненном цикле.
public enum MissionStatus { Available, Active, Completed, Failed }

/// Тип ресурса, хранимого фракцией.
public enum ResourceType { Gold, Wood, Stone, Food }