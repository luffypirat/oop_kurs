# Фронтенд курсового проекта

## Информационная система управления игровой фракцией

Стек: Blazor Server (Razor Components, интерактивный режим) + Bootstrap 5 + CSS-изоляция (.NET 10).

Фронтенд пишется **только на C#/Razor** (соответствует ограничению «без других языков»).
JS почти не нужен — вся интерактивность идёт через SignalR (уже настроен в `Program.cs`).

---

## 1. Как устроен Blazor-фронтенд

```
Components/
├── App.razor               # HTML-обёртка (тег <html>, подключение стилей, скрипт blazor.web.js)
├── Routes.razor            # маршрутизация (Router)
├── _Imports.razor          # глобальные @using для всех компонентов
├── Layout/
│   ├── MainLayout.razor    # каркас страницы (sidebar + main)
│   ├── NavMenu.razor       # меню навигации
│   └── *.razor.css         # изолированные стили для каждого компонента
├── Pages/
│   ├── Home.razor          # дашборд
│   ├── Members.razor       # список участников
│   ├── MemberForm.razor    # создание/редактирование участника
│   ├── Missions.razor      # список миссий
│   ├── MissionForm.razor   # создание/редактирование миссии
│   └── Resources.razor     # ресурсы фракции
└── Shared/
    ├── MemberCard.razor    # переиспользуемая карточка героя
    └── ConfirmDialog.razor # модалка подтверждения удаления
```

Ключевые принципы:
- Каждая страница — отдельный компонент с маршрутом (`@page "..."`).
- Компоненты заводятся автоматически — маршрутизатор сам находит их по `@page`.
- Общие блоки выносятся в `Shared/` и подключаются как теги (`<MemberCard ... />`).
- Стили пишутся в соседнем `*.razor.css` (CSS-изоляция, стиль не «утекает» между компонентами).

---

## 2. Слой навигации и каркас

### 2.1. `Routes.razor` (уже есть, править не нужно)
```razor
<Router AppAssembly="typeof(Program).Assembly" NotFoundPage="typeof(Pages.NotFound)">
    <Found Context="routeData">
        <RouteView RouteData="routeData" DefaultLayout="typeof(Layout.MainLayout)" />
        <FocusOnNavigate RouteData="routeData" Selector="h1" />
    </Found>
</Router>
```
Любая страница автоматически оборачивается в `MainLayout`.

### 2.2. `MainLayout.razor` — каркас
```razor
@inherits LayoutComponentBase

<div class="page">
    <div class="sidebar">
        <NavMenu />
    </div>
    <main>
        <article class="content px-4">
            @Body   <!-- сюда подставляется текущая страница -->
        </article>
    </main>
</div>
```

### 2.3. `NavMenu.razor` — меню (дописать пункты)
Заменить ссылки на `counter`/`weather` реальными пунктами:
```razor
<div class="nav-item px-3">
    <NavLink class="nav-link" href="" Match="NavLinkMatch.All">
        <span class="bi bi-house-door-fill-nav-menu"></span> Главная
    </NavLink>
</div>
<div class="nav-item px-3">
    <NavLink class="nav-link" href="members">
        <span class="bi bi-people-fill-nav-menu"></span> Участники
    </NavLink>
</div>
<div class="nav-item px-3">
    <NavLink class="nav-link" href="missions">
        <span class="bi bi-flag-fill-nav-menu"></span> Миссии
    </NavLink>
</div>
<div class="nav-item px-3">
    <NavLink class="nav-link" href="resources">
        <span class="bi bi-gem-nav-menu"></span> Ресурсы
    </NavLink>
</div>
```
`NavLink` сам подсвечивает активную ссылку (класс `active`).

---

## 3. Как UI обращается к бизнес-логике

Компонент получает сервис через **внедрение зависимостей (DI)**:

```razor
@page "/members"
@inject FactionService Faction

<PageTitle>Участники</PageTitle>
```

После этого внутри `@code` можно вызывать методы сервиса напрямую:
```csharp
private List<FactionMember> members = new();

protected override void OnInitialized()
{
    members = Faction.GetMembers();
}
```

Сервис регистрируется в `Program.cs`:
```csharp
builder.Services.AddSingleton<IRepository<GameFaction>, JsonRepository<GameFaction>>();
builder.Services.AddSingleton<FactionService>();
```

Жизненный цикл компонента:
- `OnInitialized()` / `OnInitializedAsync()` — загрузка данных при первом показе.
- События (клики, отправка форм) — вызовы методов сервиса + обновление UI.

---

## 4. Страницы

### 4.1. `Home.razor` — дашборд (`@page "/"`)
Что показывает:
- название и описание фракции;
- сводные показатели: число участников, суммарная сила (`Faction.TotalPower()`);
- список ресурсов (таблица/плитки);
- список активных миссий.

Пример:
```razor
@page "/"
@inject FactionService Faction

<PageTitle>Главная</PageTitle>

<h1>@Faction.GetFaction().Name</h1>
<p>@Faction.GetFaction().Description</p>

<div class="row g-3">
    <div class="col-md-4">
        <div class="card text-bg-dark">
            <div class="card-body">
                <h5>Участники</h5>
                <p class="display-6">@Members.Count</p>
            </div>
        </div>
    </div>
    <div class="col-md-4">
        <div class="card text-bg-dark">
            <div class="card-body">
                <h5>Суммарная сила</h5>
                <p class="display-6">@Power</p>
            </div>
        </div>
    </div>
</div>

@code {
    private GameFaction F => Faction.GetFaction();
    private List<FactionMember> Members => F.Members;
    private double Power => F.TotalPower();
}
```

### 4.2. `Members.razor` — список участников (`@page "/members"`)
Что показывает:
- переиспользуемые карточки участников (`@foreach` по списку);
- кнопки «Изменить» и «Удалить» у каждого;
- кнопка «Добавить участника» → переход на `/members/new`.

Пример с делегированием в `MemberCard`:
```razor
@foreach (var member in members)
{
    <MemberCard Member="member"
                OnEdit="() => Edit(member)"
                OnDelete="() => ConfirmDelete(member)" />
}
```

Логика удаления с подтверждением:
```razor
<ConfirmDialog Show="showConfirm"
               Message="@("Удалить " + deleting?.Name + "?")"
               OnConfirm="DeleteConfirmed"
               OnCancel="() => showConfirm = false" />

@code {
    private bool showConfirm;
    private FactionMember? deleting;

    private void ConfirmDelete(FactionMember m) { deleting = m; showConfirm = true; }

    private void DeleteConfirmed()
    {
        if (deleting is not null) Faction.DeleteMember(deleting.Id);
        showConfirm = false;
        reload(); // перечитать список
    }
}
```

### 4.3. `MemberForm.razor` — создание/редактирование (`@page "/members/new"`, `@page "/members/{Id:guid}"`)
Один компонент обслуживает оба случая (по `Id` в маршруте определяем: новая запись или правка).

Форма + валидация через `EditForm` и `DataAnnotations`:
```razor
<EditForm Model="model" OnValidSubmit="Save">
    <DataAnnotationsValidator />
    <ValidationSummary />

    <div class="mb-3">
        <label class="form-label">Имя</label>
        <InputText @bind-Value="model.Name" class="form-control" />
    </div>

    <div class="mb-3">
        <label class="form-label">Класс</label>
        <InputSelect @bind-Value="model.Class" class="form-select">
            <option value="@CharacterClass.Warrior">Воин</option>
            <option value="@CharacterClass.Mage">Маг</option>
            <option value="@CharacterClass.Archer">Лучник</option>
            <option value="@CharacterClass.Healer">Лекарь</option>
        </InputSelect>
    </div>

    <div class="mb-3">
        <label class="form-label">Уровень</label>
        <InputNumber @bind-Value="model.Level" class="form-control" />
    </div>

    <button type="submit" class="btn btn-primary">Сохранить</button>
</EditForm>
```

Модель формы с атрибутами валидации:
```csharp
public class MemberInput
{
    [Required(ErrorMessage = "Введите имя")]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = "";

    public CharacterClass Class { get; set; }

    [Range(1, 100, ErrorMessage = "Уровень от 1 до 100")]
    public int Level { get; set; } = 1;
}
```

Сохранение:
```csharp
private void Save()
{
    if (editingId is null)
        Faction.AddMember(model);   // новая запись
    else
        Faction.UpdateMember(editingId.Value, model); // правка
    Navigation.NavigateTo("/members");
}
```
Переходы между страницами делаются через `@inject NavigationManager Navigation` и `NavigateTo("...")`.

### 4.4. `Missions.razor` — список миссий (`@page "/missions"`)
Что показывает:
- таблицу/карточки миссий: название, сложность, статус, назначенные герои;
- кнопки: «Начать», «Завершить», «Изменить», «Удалить»;
- «Добавить миссию» → `/missions/new`.

Статус отображается бейджем Bootstrap:
```razor
<span class="badge @BadgeFor(m.Status)">@m.Status</span>

@code {
    private string BadgeFor(MissionStatus s) => s switch
    {
        MissionStatus.Available => "text-bg-secondary",
        MissionStatus.Active    => "text-bg-primary",
        MissionStatus.Completed => "text-bg-success",
        _ => ""
    };
}
```

### 4.5. `MissionForm.razor` — создание/редактирование миссии
Аналогично `MemberForm`: поля название, описание, сложность (`InputNumber`),
награда — тип ресурса (`InputSelect`) + количество (`InputNumber`).

### 4.6. `Resources.razor` — ресурсы (`@page "/resources"`)
Что показывает:
- таблицу со всеми `ResourceType` и их количеством;
- кнопки «Пополнить» / «Списать» (с вводом количества).

```razor
@foreach (var type in Enum.GetValues<ResourceType>())
{
    <tr>
        <td>@type</td>
        <td>@Faction.GetResource(type)</td>
        <td>
            <button class="btn btn-sm btn-outline-success" @onclick="() => Add(type)">+</button>
            <button class="btn btn-sm btn-outline-danger" @onclick="() => Spend(type)">–</button>
        </td>
    </tr>
}
```

---

## 5. Переиспользуемые компоненты (`Shared/`)

### 5.1. `MemberCard.razor` — карточка героя
Принимает данные и колбэки как параметры:
```razor
<div class="card text-bg-dark mb-3">
    <div class="card-body">
        <h5 class="card-title">@Member.Name</h5>
        <p class="mb-1">@Member.RoleName · @Member.Class</p>
        <p class="mb-1">Уровень: @Member.Level · Сила: @Member.CalculatePower()</p>
        <button class="btn btn-sm btn-outline-light" @onclick="OnEdit">Изменить</button>
        <button class="btn btn-sm btn-outline-danger" @onclick="OnDelete">Удалить</button>
    </div>
</div>

@code {
    [Parameter] public required FactionMember Member { get; set; }
    [Parameter] public EventCallback OnEdit { get; set; }
    [Parameter] public EventCallback OnDelete { get; set; }
}
```
Параметры передаются из родителя как атрибуты: `<MemberCard Member="m" OnEdit="..." OnDelete="..." />`.

### 5.2. `ConfirmDialog.razor` — модалка подтверждения
Показывается при `Show="true"`, при подтверждении вызывает `OnConfirm`.
```razor
@if (Show)
{
    <div class="modal d-block" tabindex="-1">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-body">@Message</div>
                <div class="modal-footer">
                    <button class="btn btn-secondary" @onclick="OnCancel">Отмена</button>
                    <button class="btn btn-danger" @onclick="OnConfirm">Удалить</button>
                </div>
            </div>
        </div>
    </div>
}

@code {
    [Parameter] public bool Show { get; set; }
    [Parameter] public string Message { get; set; } = "";
    [Parameter] public EventCallback OnConfirm { get; set; }
    [Parameter] public EventCallback OnCancel { get; set; }
}
```

---

## 6. Оформление (тема и стили)

### 6.1. Тёмная «игровая» тема
Фронтенд геймдев-направления должен выглядеть «игровым». Проще всего — тёмная тема:
- переопределить CSS-переменные Bootstrap 5;
- светлый текст на тёмном фоне;
- акцентные цвета для ролей/классов героев.

Ключевые переменные можно задать в `wwwroot/app.css` (или подключить готовую тёмную сборку).

### 6.2. CSS-изоляция
Для каждого компонента рядом создаётся файл:
```
Members.razor
Members.razor.css
```
Стили из `Members.razor.css` применяются только внутри `Members.razor`.
Подключение вручную не нужно — Blazor делает это сам (классы scope-ятся).

### 6.3. Иконки
В шаблоне уже используются классы вида `bi bi-*`. Bootstrap Icons можно подключить
одним `<link>` в `App.razor` (CDN или локальная папка в `wwwroot/lib`), тогда иконки
работают в `NavMenu` и карточках.

---

## 7. Что нужно поправить в существующем шаблоне

1. **`NavMenu.razor`** — заменить `counter`/`weather` на `members`, `missions`, `resources`.
2. **`Home.razor`** — заменить `Hello, world!` на дашборд фракции.
3. **`MainLayout.razor`** — убрать/заменить ссылку `About` (строка `top-row`).
4. **`Program.cs`** — добавить регистрацию сервисов и вызов `EnsureSeeded()` при старте.
5. **`_Imports.razor`** — добавить `@using oop_kurs.Models` и `@using oop_kurs.Services`,
   чтобы не писать полные имена в каждой странице.

---

## 8. Сводка: маршруты

| Страница | Маршрут | Что делает |
|---|---|---|
| `Home` | `/` | Дашборд: сводка, сила, ресурсы, активные миссии |
| `Members` | `/members` | Список участников + CRUD-кнопки |
| `MemberForm` | `/members/new`, `/members/{Id:guid}` | Создание/редактирование участника |
| `Missions` | `/missions` | Список миссий + CRUD-кнопки |
| `MissionForm` | `/missions/new`, `/missions/{Id:guid}` | Создание/редактирование миссии |
| `Resources` | `/resources` | Управление ресурсами |
| `NotFound` | `/not-found` | Страница 404 |

---

## 9. Порядок создания фронтенда

1. Обновить `NavMenu` и `MainLayout`.
2. Добавить сервисы в `Program.cs` и `_Imports.razor`.
3. Написать `Home` (дашборд).
4. Написать `Members` + `MemberCard` + `ConfirmDialog`.
5. Написать `MemberForm` (создание/редактирование).
6. Написать `Missions` + `MissionForm`.
7. Написать `Resources`.
8. Применить тёмную тему и причёсанные стили в `*.razor.css`.
9. Прогнать сценарии: добавить → изменить → удалить героя; создать → завершить миссию; списать ресурс.