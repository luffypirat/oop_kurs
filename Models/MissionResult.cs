namespace oop_kurs.Models;

/// Итог выполнения миссии — боевой исход отряда.
public record MissionResult(
    bool Victory,
    double SquadPower,
    double RequiredPower,
    int Earned,
    string Message);