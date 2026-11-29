# LogHub — вариант 12

Обработка Nginx `error.log` с записью в файл и SQLite.

## Состав
- `LogHub/Parsing` — разбор строк Nginx error.log;
- `LogHub/Filtering` — фильтрация по уровню;
- `LogHub/Formatting` — форматирование;
- `LogHub/Sinks` — независимые приёмники файла и SQLite;
- `LogHub/Processing` — координация конвейера и счётчики.

## Запуск из кода
`LogHubRunner.Run("nginx-error.log", "info")` читает входной файл и автоматически обнаруживает реализации `ILogSink` с конструктором без параметров в сборке. По умолчанию создаются `logs-output.txt` и `logs.db`.

HTTP-код сохраняется, только если он явно присутствует в тексте записи Nginx error.log. В обычных строках error.log код ответа может отсутствовать.
