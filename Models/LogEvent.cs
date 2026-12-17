namespace oop_kurs.Models;

/// Запись в журнале событий фракции (хроника).
public record LogEvent(DateTime Time, string Text);