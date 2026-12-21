# DEPRECATED: As of version 1.1.8, the DTO includes the lesson time.

# Time Project

**Time** — микросервис для определения времени пары, который зависит от **Lesson (soft)**, **Hash** и **Dto**.  

Система колледжа сама по себе не содержит информации о времени пар (`Dto.Source.LessonDto`), поэтому этот сервис **восполняет эту потребность**, предоставляя точное время занятий.

По сути, это **обёртка над `timetable.js`**, который используется на сайте колледжа для вычисления времени пар.

## API Endpoints

- **`POST /Time`**  
  В body передается `Dto.Timetable.LessonDto`.  
  Возвращает либо **ошибку**, либо **200 с `Dto.Timetable.LessonTimeDto`**.

- **`GET /Time/{id}`**  
  Принимает `Guid` из `Dto.Timetable.LessonDto`.  
  Возвращает либо **ошибку**, либо **404**, если время ранее не вычислялось, иначе — `Dto.Timetable.LessonTimeDto`.

- **`DELETE /Time`**  
  Принимает в теле `{"ids": [...]}`.  
  Удаляет из кеша указанные `Dto.Timetable.LessonTimeDto`.

## Конфигурация

Все настройки описаны в **`Time.Options`**.

## Запуск проекта на Linux

Обязательное условие: **dotnet SDK** установлен.

### Сборка и публикация
```bash
dotnet build -c Release
dotnet publish -c Release -o ./publish
````

### Настройка окружения

Перед запуском необходимо указать переменные окружения:

```bash
export ASPNETCORE_ENVIRONMENT=Production
export DOTNET_NOLOGO=true
export ASPNETCORE_URLS="http://*:5001"
```

### Настройка конфигурации

1. Скопировать файл `appsettings.json` в `appsettings.Production.json`:

```bash
cp appsettings.json appsettings.Production.json
```

2. Вписать нужные настройки в `appsettings.Production.json`.

### Запуск

```bash
dotnet ./publish/Time.dll
```

Сервис будет доступен на порту 5001 и готов принимать запросы в соответствии с описанными API.
