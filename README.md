# Inkwell

Кроссплатформенный редактор документов на Avalonia. Сейчас доступен ранний MVP для простого редактирования текста и работы с DOCX; поддержка форматирования, сложной структуры DOCX, таблиц и полноценного PDF-экспорта ещё не завершена.

## Структура решения

- `Inkwell.Core` — модели документа и интерфейсы; цель `netstandard2.1`.
- `Inkwell.Services` — операции редактирования, команды Undo/Redo и бизнес-логика.
- `Inkwell.IO` — импорт/экспорт DOCX и экспорт PDF.
- `Inkwell.AI` — интеграционная основа для ONNX-моделей; инференс пока не реализован.
- `Inkwell.Config` — модель и JSON-хранилище настроек.
- `Inkwell.App` — Avalonia UI и настройка DI; целевая платформа сейчас `net8.0`.
- `tests/Inkwell.Core.Tests` — unit-тесты Core, Services и IO.

Общие настройки nullable reference types и implicit usings задаются в `Directory.Build.props`. CI собирает приложение и запускает тесты на Windows и Linux.

## Запуск (Windows)

Требуется установленный .NET 8 SDK. Из корня репозитория выполните:

```powershell
dotnet run --project src\Inkwell.App\Inkwell.App.csproj
```

При первом запуске NuGet восстановит зависимости проекта. Чтобы запустить тесты:

```powershell
dotnet test tests\Inkwell.Core.Tests\Inkwell.Core.Tests.csproj
```

> Проекты приложения сейчас нацелены на .NET 8. Убедитесь, что установленный SDK и runtime соответствуют этой версии.