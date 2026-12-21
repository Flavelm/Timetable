# Timetable

Платформа для работы с расписанием учебного заведения: набор .NET-сервисов, который получает расписание из внешнего источника, вычисляет изменения, хранит их в PostgreSQL и доставляет пользователям через HTTP API и Telegram-бота.

Решение — единый `Timetable.sln` (12 проектов, `net8.0`).

## Содержание

- [Архитектура](#архитектура)
- [Проекты](#проекты)
- [Дочерние README](#дочерние-readme)
- [Требования](#требования)
- [Сборка и запуск](#сборка-и-запуск)
- [Конфигурация](#конфигурация)
- [Тесты](#тесты)

## Архитектура

```
Внешний источник расписания (HTTP API колледжа)
        │
        ├── Delta (таймер, Source vs State) ──► Hash-сравнение ──► DifferenceList ──► Hook-клиенты
        │                                                                                   │
        ├── TimetableHookApi (таймер, ChangeTracker + PostgreSQL) ──► API /Timetable, /Hook, /Health
        │                                                                                   │
        └── Lesson (PostgreSQL, CRUD + Difference endpoints)                                │
                     ▲                                                                      │
                     │ BackendClient (ApiKey)                                              │
        TimetableTelegramBot ───────────────────────────────────────────────────────────────┘
        (кэш, команды /timetable /filter /subscribe, фильтры, уведомления, webhook /Timetable/update)
```

Ключевая идея — **единая система идентификации** (`Hash`): идентификатор объекта вычисляется как MD5-хеш детерминированной сериализации DTO и одинаков во всех сервисах. Это позволяет сравнивать расписание из разных источников и состояний без общего хранилища и передавать изменения в виде `DifferenceList<T>`.

Общие контракты (`Dto`) и хеширование (`Hash`) выделены в отдельные библиотеки и подключаются ко всем сервисам как проектные ссылки (с версионированием для публикации в NuGet).

## Проекты

| Проект | Тип | Назначение | Документация |
|---|---|---|---|
| [Dto](Dto/) | classlib | Общие DTO и конвертеры: `Source` (внешние системы), `Timetable`, `Delta`, `Backend`, `Gateway`; соглашение иммутабельности `IDto` | [Dto/README.md](Dto/README.md) |
| [Hash](Hash/) | classlib | Вычисление стабильных ID объектов (`Group`, `Teacher`, `Room`, `Week`, `Lesson`, `Moodle`) | [Hash/README.md](Hash/README.md) |
| [Time](Time/) | Web API | Время пары через JS-движок **Jint** (`timetable.js`), кэш в **Memcached** | [Time/README.md](Time/README.md) — **DEPRECATED** |
| [TimetableHookApi](TimetableHookApi/) | Web API + EF Core (Npgsql) | Сбор изменений по таймеру, ChangeTracker'ы, хранение состояния и истории, API расписания и webhook-подписок | — |
| [Delta](Delta/) | Web API / hosted service | Сравнение источника и состояния (Source vs State), рассылка изменений во внешние hook-клиенты | — |
| [Lesson](Lesson/) | Web API + EF Core (Npgsql/InMemory) | CRUD-хранилище групп, преподавателей, аудиторий, недель и пар + применение `DifferenceList` | — |
| [TimetableTelegramBot](TimetableTelegramBot/) | ASP.NET Core + Telegram.Bot + EF Core (Npgsql) | Telegram-бот: команды, фильтры, подписки, уведомления об изменениях, форматирование сообщений | — |
| `*.Tests` | xUnit | Тесты для `Delta`, `Dto`, `Lesson`, `TimetableHookApi`, `TimetableTelegramBot` | — |

## Дочерние README

- **[Dto/README.md](Dto/README.md)** — структура DTO, соглашение `IDto`, сборка и публикация NuGet-пакета в локальный feed.
- **[Hash/README.md](Hash/README.md)** — назначение ID (PK БД, ключ хеша), соглашение единой идентификации между микросервисами.
- **[Time/README.md](Time/README.md)** — API `POST/GET/DELETE /Time`, настройка окружения и запуск на Linux (проект устарел: время пары уже включено в DTO).

Остальные сервисы пока не имеют собственных README; их конфигурация и поведение описаны в `appsettings.json` и `Program.cs` соответствующих проектов.

## Требования

- .NET SDK 8.0
- PostgreSQL (для `TimetableHookApi`, `Lesson`, `TimetableTelegramBot`)
- Memcached (опционально, для `Time`)
- Docker — только для `TimetableTelegramBot` (`TimetableTelegramBot/Dockerfile`, runtime `linux-x64`)

## Сборка и запуск

```bash
# сборка всего решения
dotnet build Timetable.sln

# запуск конкретного сервиса
dotnet run --project TimetableHookApi
dotnet run --project Delta
dotnet run --project Lesson
dotnet run --project TimetableTelegramBot
dotnet run --project Time

# публикация
dotnet publish TimetableHookApi -c Release -o ./publish
```

Порты из `Properties/launchSettings.json` (профиль `http`):

| Сервис | URL |
|---|---|
| TimetableHookApi | `http://localhost:5184` |
| Time | `http://localhost:5020` |
| Lesson | `http://localhost:5020` |
| TimetableTelegramBot | `http://localhost:5020` |

В Development у `TimetableHookApi` и `TimetableTelegramBot` включён Swagger (`/swagger`).

> Порты `Time`, `Lesson` и `TimetableTelegramBot` в `launchSettings.json` совпадают — при одновременном локальном запуске переопределяйте `ASPNETCORE_URLS`.

## Конфигурация

Каждый сервис читает `appsettings.json`, `appsettings.{Environment}.json` (опционально), `appsettings.secrets.json` (опционально) и переменные окружения. Файлы `appsettings*.json`, кроме `appsettings.example.json`, исключены из Git в `.gitignore`; для локального запуска используйте `appsettings.example.json` соответствующего проекта как шаблон.

Основные параметры:

- **TimetableHookApi** — `ConnectionStrings:Npgsql`, `Url` (источник расписания), `ApiKey`, `WeeksCheckCount`, `DelayBetweenComparisons`, `Proxy:*`, `BackendStatusHooks`.
- **Delta** — `Client:SourceTimetableClient`, `Client:StateTimetableClient`, `Client:LessonHookClient`, `Client:TimeHookClient`, `Collector:WeeksCheckCount`, `DelayBetweenComparisons`.
- **Lesson** — `ConnectionStrings:Npgsql` (в Production используется PostgreSQL, в Development — InMemory).
- **TimetableTelegramBot** — `ConnectionStrings:Npgsql`, `Secret:*` (`TelegramToken`, `Admin`, `ApiKey`, `Backend`, `BackendSecret`, `Time`, `Proxy`, `Hook`), `Commands`, `CommandTemplates`, `Messages`, `Model:Format`, `Model:Time`, `HookId`.
- **Time** — `EnyimMemcached`, `CacheOptions`, `TimetableClientOptions`, `LessonClientOptions`, `TimeModelOptions` (см. [Time/README.md](Time/README.md)).

## Тесты

```bash
dotnet test Timetable.sln
```

Используется xUnit + coverlet. Покрытие неоднородное: часть тестовых проектов (`TimetableHookApi.Tests`, `TimetableTelegramBot.Tests`) содержит только заготовки.