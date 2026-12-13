namespace oop_kurs.Models;

/// <summary>
/// Обработка общих исключений
/// </summary>
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}