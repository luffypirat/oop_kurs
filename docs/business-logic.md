# Бизнес-логика курсового проекта

## Информационная система управления игровой фракцией

Дисциплина: ООП
Стек: C# / ASP.NET Core Blazor Server / .NET 10
Хранилище: JSON-файл (`Data/faction.json`)

---

## 1. Общая архитектура

Проект разделён на три логических слоя. Бизнес-логика сосредоточена в слоях
**Models** и **Services**; слой **UI** только отображает данные и вызывает сервис.

```
┌─────────────────────────────────────────────────────────────┐
│ UI (Components/) — Razor-компоненты                         │
│   Home, Members, MemberForm, Missions, MissionForm,          │
│   Resources, ConfirmDialog, MemberCard                       │
└───────────────────────────┬─────────────────────────────────┘
                            │ вызовы методов
                            ▼
┌─────────────────────────────────────────────────────────────┐
│ Services/FactionService — бизнес-фасад (публичный API)       │
│   CRUD участников / миссий / ресурсов, обработка ошибок      │
└──────────────┬──────────────────────────┬───────────────────┘
               ▼                          ▼
┌──────────────────────────┐  ┌────────────────────────────────┐
│ Models/ — домен          │  │ Services/IRepository<T>        │
│   GameFaction (агрегат)  │  │   + JsonRepository<T>          │
│   FactionMember и т.д.   │  │   (чтение/запись JSON-файла)   │
└──────────────────────────┘  └────────────────────────────────┘
```

Принципы:
- **Вся бизнес-логика** — в `Models` (правила сущностей) и `Services/FactionService`
  (оркестрация). В разметке Razor бизнес-логики нет.
- **Инкапсуляция**: поля с `private set`, изменение — только через методы.
- **Полиморфизм**: расчёт силы героя зависит от его роли, но фракция вызывает
  единый `CalculatePower()`, не зная конкретного типа.

---

## 2. Карта «класс → файл → папка»

| Файл | Тип/класс | Назначение |
|---|---|---|
| `Models/Enums.cs` | 3 перечисления | Справочные значения |
| `Models/Resource.cs` | `struct Resource` | Единица ресурса (value-тип) |
| `Models/FactionMember.cs` | `abstract class FactionMember` | Базовый класс героя |
| `Models/Leader.cs` | `class Leader : FactionMember` | Наследник-лидер |
| `Models/Officer.cs` | `class Officer : FactionMember` | Наследник-офицер |
| `Models/Soldier.cs` | `class Soldier : FactionMember` | Наследник-боец |
| `Models/Mission.cs` | `class Mission` | Игровая миссия |
| `Models/GameFaction.cs` | `class GameFaction` | Корневой агрегат состояния |
| `Models/DomainException.cs` | `class DomainException : Exception` | Своё исключение домена |
| `Services/IRepository.cs` | `interface IRepository<T>` | Контракт хранилища |
| `Services/JsonRepository.cs` | `class JsonRepository<T> : IRepository<T>` | Реализация на JSON-файле |
| `Services/FactionService.cs` | `class FactionService` | Бизнес-фасад |
| `Components/…` | Razor-компоненты | Пользовательский интерфейс |

---

## 3. Детальное описание классов и их логики

### 3.1. `Enums.cs` — перечисления

```csharp
enum CharacterClass { Warrior, Mage, Archer, Healer } // класс героя
enum MissionStatus   { Available, Active, Completed }  // жизненный цикл миссии
enum ResourceType    { Gold, Wood, Stone, Food }       // типы ресурсов
```

Логика: отсутствует. Перечисления задают набор допустимых значений, который
используется в свойствах классов и в выпадающих списках форм (`<InputSelect>`).

---

### 3.2. `Resource.cs` — «значение ресурса»

Тип: `struct` (value-семантика — ресурс является значением, а не объектом со ссылкой).

Поля:
- `ResourceType Type` — тип ресурса (`Gold`, `Wood`, `Stone`, `Food`).
- `int Amount` — количество, `private set`.

Бизнес-правило:
- `Amount` не может быть отрицательным. При попытке присвоить отрицательное
  значение выбрасывается `DomainException`.

Методы:
- `void Increase(int value)` — пополнить.
- `void Decrease(int value)` — списать (с проверкой на нехватку).

---

### 3.3. `FactionMember.cs` — абстрактный базовый класс героя

Тип: `abstract class` (нельзя создать экземпляр напрямую — только через наследников).

Свойства (инкапсуляция: `private set` + валидация):
- `Guid Id` — уникальный идентификатор (инициализируется при создании).
- `string Name` — имя; не пустое, длина 2–50 символов.
- `int Level` — уровень; в диапазоне 1–100.
- `CharacterClass Class` — класс героя.
- `DateTime JoinDate` — дата вступления во фракцию.

Бизнес-правила (проверяются в setter-ах):
- Пустое/слишком короткое/слишком длинное имя → `DomainException`.
- Уровень вне диапазона 1–100 → `DomainException`.

Методы (точки полиморфизма):
- `abstract string RoleName { get; }` — потомок сам сообщает название роли.
- `virtual double CalculatePower()` — базовая формула силы:
  `Level * коэффициент класса` (коэффициент зависит от `CharacterClass`).
- `virtual string GetSummary()` — строка-описание для карточки в UI.

---

### 3.4. `Leader.cs`, `Officer.cs`, `Soldier.cs` — наследники

Каждый переопределяет `RoleName` и `CalculatePower()`. Демонстрация
**наследования** и **полиморфизма**.

#### `Leader : FactionMember`
- `RoleName => "Лидер"`.
- Собственное свойство `int LeadershipBonus` — бонус лидерства.
- `override CalculatePower()` — формула с лидерским множителем
  (усиливает не только себя, но учитывается в суммарной силе фракции).

#### `Officer : FactionMember`
- `RoleName => "Офицер"`.
- Собственное свойство `string SquadName` — название подразделения.
- `override CalculatePower()` — средний множитель силы.

#### `Soldier : FactionMember`
- `RoleName => "Боец"`.
- Собственное свойство `bool IsVeteran` — ветеран (даёт процентный бонус к силе).
- `override CalculatePower()` — базовый расчёт + бонус ветерана.

Итоговая логика: у каждой роли своя формула силы. Фракция суммирует силу,
вызывая общий `CalculatePower()`; конкретный тип роли ей не важен.

---

### 3.5. `Mission.cs` — игровая миссия

Свойства:
- `Guid Id` — идентификатор.
- `string Title` — название (не пустое).
- `string Description` — описание.
- `int Difficulty` — сложность (1–10).
- `Resource Reward` — награда (ресурс + количество).
- `MissionStatus Status` — текущее состояние (`Available → Active → Completed`).
- `List<Guid> AssignedMemberIds` — список назначенных героев (по идентификатору).

Бизнес-правила:
- `Assign(Guid memberId)` — назначить героя; повторное назначение того же героя
  запрещено (`DomainException`).
- `Start()` — переводит `Available → Active`.
- `Complete()` — переводит `Active → Completed`; завершить миссию в статусе
  `Available` нельзя (`DomainException`).

---

### 3.6. `GameFaction.cs` — корневой агрегат (ядро бизнес-логики)

Владеет всем состоянием системы.

Свойства:
- `string Name` — название фракции.
- `string Description` — описание.
- `List<FactionMember> Members` — участники.
- `List<Mission> Missions` — миссии.
- `Dictionary<ResourceType, int> Resources` — запасы ресурсов.

Методы и правила:

- `AddMember(FactionMember member)` — добавить участника.
- `RemoveMember(Guid id)` — удалить участника.
  **Нельзя удалить единственного лидера фракции** → `DomainException`.
- `UpdateMember(Guid id, ...)` — изменить данные участника.
- `AddMission(Mission mission)` / `RemoveMission(Guid id)` — управление миссиями.
- `AssignMemberToMission(Guid memberId, Guid missionId)` — назначить героя на миссию
  (проверяет существование героя и миссии).
- `CompleteMission(Guid missionId)` — завершить миссию и
  **перевести награду в ресурсы** (`ChangeResource(Reward.Type, +Reward.Amount)`).
- `ChangeResource(ResourceType type, int delta)` — пополнить/списать ресурс;
  списание при нехватке → `DomainException`.
- `GetResource(ResourceType type)` — получить текущее количество ресурса.
- `TotalPower()` — суммарная сила фракции = сумма `CalculatePower()` всех участников.

Смысл: все инварианты (правила целостности) системы живут именно здесь.
Ни одна операция не может нарушить состояние фракции в обход этих методов.

---

### 3.7. `DomainException.cs` — своё исключение

```csharp
class DomainException : Exception
```

Единый тип ошибок домена: пустое имя, удаление единственного лидера, нехватка
ресурсов, неверный переход статуса миссии и т.д.
Ловится в сервисе и интерфейсе через `catch (DomainException ex)`, после чего
пользователю показывается понятное сообщение.

---

## 4. Слой данных (`Services/`)

### 4.1. `IRepository.cs` — обобщённый контракт хранилища

```csharp
interface IRepository<T> {
    IEnumerable<T> GetAll();
    T? GetById(Guid id);
    void Add(T item);
    void Update(T item);
    void Delete(Guid id);
    void Save();   // записать изменения в файл
}
```

Логика: объявляет операции, но не хранит данные. Даёт **подменяемость**
(можно позже написать `SqlRepository<T>` без изменения остального кода).

### 4.2. `JsonRepository.cs` — реализация на JSON-файле

- Внутри хранит `List<T>` в памяти.
- Путь к файлу: `Data/faction.json`.
- `Add/Update/Delete` изменяют список и вызывают `Save()`.
- `Save()` сериализует список через `System.Text.Json` в файл.
- При создании читает существующий файл в `List<T>` (если файл есть).

Правило: **любое изменение сразу сохраняется**, поэтому данные переживают перезапуск.

Нюанс сериализации: при записи абстрактного `FactionMember` в JSON может
потребоваться кастомный `JsonConverter`, чтобы при чтении восстановить конкретный
тип (`Leader`/`Officer`/`Soldier`), а не базовый `FactionMember`.

### 4.3. `FactionService.cs` — бизнес-фасад (публичный API для UI)

Единственный слой, с которым работает интерфейс.

Методы:
- `GameFaction GetFaction()` — получить текущую фракцию.
- `void EnsureSeeded()` — при первом запуске, если файла нет, создать фракцию
  с 3–4 стартовыми героями и 1 миссией (чтобы интерфейс не был пустым).
- Участники: `AddMember(...)`, `UpdateMember(...)`, `DeleteMember(Guid)`,
  `GetMembers()`.
- Миссии: `AddMission(...)`, `UpdateMission(...)`, `DeleteMission(Guid)`,
  `AssignMemberToMission(...)`, `CompleteMission(...)`, `GetMissions()`.
- Ресурсы: `AddResource(...)`, `SpendResource(...)`, `GetResources()`.

Каждый метод оборачивает обращение к `GameFaction` в `try/catch` и ловит
`DomainException`, возвращая интерфейсу понятный статус/сообщение об ошибке.

---

## 5. Сценарии работы (как связана логика)

### 5.1. Добавление участника
1. `MemberForm` собирает данные и вызывает `FactionService.AddMember(...)`.
2. Сервис создаёт нужный тип героя (`Leader`/`Officer`/`Soldier`).
3. Конструктор/сеттеры проверяют имя и уровень (валидация) — при ошибке `DomainException`.
4. `GameFaction.AddMember(...)` добавляет героя в `Members`.
5. Репозиторий сохраняет `faction.json`.
6. UI обновляется через SignalR, новый герой появляется в списке.

### 5.2. Удаление участника
1. UI вызывает `FactionService.DeleteMember(id)`.
2. `GameFaction.RemoveMember(id)` проверяет, не является ли удаляемый герой
   единственным лидером. Если да — `DomainException`, операция отклонена.
3. Иначе герой удаляется, изменения сохраняются в файл.

### 5.3. Завершение миссии
1. UI вызывает `FactionService.CompleteMission(id)`.
2. `mission.Complete()` проверяет, что миссия активна.
3. `GameFaction.CompleteMission` вызывает `ChangeResource(Reward.Type, +Reward.Amount)`.
4. Запас ресурса увеличивается, состояние сохраняется.
5. На дашборде видно рост ресурсов.

### 5.4. Списание ресурса
1. UI вызывает `FactionService.SpendResource(type, amount)`.
2. `ChangeResource` проверяет достаточность ресурса; при нехватке — `DomainException`.
3. Иначе ресурс списывается, изменения сохраняются.

---

## 6. Формат JSON (схема `faction.json`)

```json
{
  "Name": "Железный Легион",
  "Description": "Орден, защищающий рубежи королевства",
  "Members": [
    {
      "Id": "…guid…",
      "Name": "Артур",
      "Level": 10,
      "Class": "Warrior",
      "LeadershipBonus": 5
    }
  ],
  "Missions": [
    {
      "Id": "…guid…",
      "Title": "Оборона форта",
      "Description": "…",
      "Difficulty": 5,
      "Reward": { "Type": "Gold", "Amount": 300 },
      "Status": "Available",
      "AssignedMemberIds": []
    }
  ],
  "Resources": {
    "Gold": 500,
    "Wood": 300,
    "Stone": 200,
    "Food": 150
  }
}
```

---

## 7. Сводка бизнес-правил (инварианты)

1. Имя участника — не пустое, длина 2–50 символов.
2. Уровень участника — от 1 до 100.
3. Количество ресурса — не может быть отрицательным.
4. Сложность миссии — от 1 до 10.
5. Нельзя удалить единственного лидера фракции.
6. Нельзя назначить одного героя на одну миссию дважды.
7. Завершить можно только активную миссию (`Active`).
8. При завершении миссии награда прибавляется к ресурсам.
9. Нельзя списать больше ресурсов, чем есть в наличии.
10. Любое изменение немедленно сохраняется в `faction.json`.

---

## 8. Соответствие требованиям задания (ООП)

| Требование | Реализация |
|---|---|
| Абстрактный класс | `FactionMember` |
| Наследование | `Leader` / `Officer` / `Soldier : FactionMember` |
| Полиморфизм | `virtual/override CalculatePower()`, `RoleName` |
| Виртуальные методы | `CalculatePower()`, `GetSummary()` |
| Инкапсуляция | `private set` + валидация в свойствах |
| Структуры | `Resource` |
| Обобщения (generics) | `IRepository<T>`, `JsonRepository<T>` |
| Интерфейсы | `IRepository<T>` |
| Исключения | `DomainException`, `try/catch` в сервисе |
| CRUD | участники, миссии, ресурсы |
| Постоянное хранилище | JSON-файл через `JsonRepository` |
| Геймдев-блок | `Mission`, `CharacterClass`, расчёт силы, игровая тема UI |