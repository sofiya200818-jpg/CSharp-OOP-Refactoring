# Modular Architecture

## Responsibility and dependency direction

`Project/CLI` is the entry point and user interaction layer. It uses commands, parser, context, and presenter to coordinate operations.

`Core/Characters` contains character models, equipment, and game rules.

`Core/Text` contains the structured document tree, builders, and text element models. Core modules do not reference CLI or infrastructure projects.

`Infra/Display` contains `IDisplay` and the console implementation. CLI can use the display abstraction instead of directly binding all interaction to the console.

`Infra/Data` contains repository abstractions and in-memory implementations for characters and documents. This keeps storage access separate from command code.

## Replaceability
Console display can be replaced with another `IDisplay` implementation. Repository implementations can be replaced with persistent storage implementations without changing core models.

## Project graph

- `Project.CLI` references `Core.Characters`, `Core.Text`, `Infra.Display`, `Infra.Data`.
- `Infra.Data` references the core modules for its repository types.
- `Infra.Display` is independent.
- `Game.App` references `Core.Characters`.
- `Text.App` references `Core.Text`.

## Tests

The `Tests` module contains automated checks for the command parser and registry, structured text and text builder, in-memory repositories, and character stats/abilities/combat. Tests are written using xUnit.

Run the tests from the solution folder with:

```bash
dotnet test ./Tests/Tests.csproj
```

## Infra/WebApi
Модуль `Infra/WebApi` відповідає за HTTP-запити до зовнішнього Genshin API. `GenshinApiClient` отримує списки персонажів і зброї, завантажує деталі у форматі JSON та перетворює їх на DTO `ApiCharacter` і `ApiWeapon`. Інтерфейс `IGameDataClient` дозволяє підміняти API-клієнт у тестах.

## Tests
Модуль `Tests` містить unit-тести основної логіки та HTTP-клієнта. Для перевірки мережевих запитів використовується підмінений `HttpMessageHandler`, тому тестам не потрібне реальне підключення до API.
