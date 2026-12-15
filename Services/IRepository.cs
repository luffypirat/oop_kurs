namespace oop_kurs.Services;

/// <summary>
/// Обобщённый контракт хранилища: загрузка и сохранение состояния любой сущности.
/// Ограничение «where T : class» сужает тип до ссылочных (это и есть ограничение обобщений).
/// </summary>
/// <typeparam name="T">Тип сохраняемой сущности (ссылочный).</typeparam>
public interface IRepository<T> where T : class
{
    /// <summary>Загружает состояние из хранилища (null, если данных ещё нет).</summary>
    T? Load();

    /// <summary>Сохраняет состояние в хранилище.</summary>
    void Save(T item);
}