namespace oop_kurs.Models;


public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}