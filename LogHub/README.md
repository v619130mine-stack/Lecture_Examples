# LogHub — вариант 12

Обработка Nginx `error.log` с записью в SQLite и выбранный выходной канал.

## Состав
- `LogHub/Configuration` — три реализации `IConfigService`: классический Singleton, Singleton через `Lazy<T>` и обычный сервис для DI;
- `LogHub/Parsing` — разбор Nginx error.log и совместимый разбор исходного формата;
- `LogHub/Filtering` и `LogHub/Formatting` — фильтрация и форматирование;
- `LogHub/Processing` — конвейер обработки с зависимостями через конструктор;
- `LogHub/Sinks` — консольный, файловый и SQLite-приёмники;
- `LogHub/Program.cs` — единственный композиционный корень.

## Запуск

Из корня репозитория:

`dotnet run --project LogHub/LogHub/LogHub.csproj`

Настройки находятся в `LogHub/LogHub/appsettings.json`. Значение `LogHub:Profile` переключает режим:
- `console` — вывод в консоль и запись в SQLite;
- `file` — вывод в файл и запись в SQLite.

Профиль можно поменять в JSON-файле перед следующим запуском; исходный код перекомпилировать не требуется. Путь к входному файлу, минимальный уровень, файл результата и база данных также задаются там.

HTTP-код сохраняется, только если он явно присутствует в тексте записи Nginx error.log. В обычных строках error.log код ответа может отсутствовать.

## Тесты

`dotnet test LogHub/LogHub.sln`

Тест с `Ignore` в `ConfigServiceTests.cs` намеренно демонстрирует зависимость классического Singleton от порядка тестов. Чтобы воспроизвести проблему, временно уберите атрибут `Ignore`, запустите `ClassicSingleton_IsolatedCheck_ExpectsNoPreviousValue` отдельно, а затем весь набор `ConfigServiceTests`.
