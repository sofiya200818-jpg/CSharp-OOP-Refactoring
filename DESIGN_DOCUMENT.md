# Design Document — CSharp OOP Refactoring Project

## 1. Purpose
The project is a modular C# application that combines a character catalog, a turn-based game, structured-text editing, a file manager, external game-data integration, local portrait caching, and a graphical Windows interface.

## 2. Technology
- C# and .NET 10
- Windows Forms for the desktop GUI (`net10.0-windows`)
- JSON for character catalog and game-save persistence
- HTTP client integration for remote character and image data
- Automated tests with the .NET test project

## 3. Architecture
The solution is divided into domain, infrastructure, application and presentation responsibilities.

- `Core/Characters`: character models, equipment, combat behavior and turn-based game engine.
- `Core/Text`: structured text model and builder.
- `Infra/Data`: repository interfaces and JSON/in-memory implementations.
- `Infra/Display`: display abstraction and console implementation.
- `Infra/WebApi`: remote API client, DTOs and local character-image cache.
- `Project/CLI`: command parsing, command registry, command context, presenters and CLI commands.
- `GUI.App`: Windows Forms graphical interface for the character catalog and turn-based game.
- `Game.App` and `Text.App`: application entry points for the corresponding modules.
- `Tests`: automated tests for domain behavior, repositories, CLI helpers, API integration and image-cache behavior.

The domain layer contains game and text rules. Infrastructure provides persistence, display and external API access. CLI and GUI projects provide user-facing interaction without moving domain rules into the interface.

## 4. Main functionality

### 4.1 Character catalog
The application supports character data, basic statistics and equipment. The GUI displays characters as cards with portraits and key information. The CLI provides commands for listing, creating, inspecting and acting with characters.

### 4.2 External API and portrait cache
`GenshinApiClient` retrieves supported remote character and weapon data. `CharacterImageCache` stores downloaded portrait images locally under `data/portraits` to avoid repeatedly downloading the same image. Internet access is required when remote data or an uncached portrait is requested.

### 4.3 Turn-based game
The game engine manages participants and turn-based actions. The GUI provides controls for game actions and displays an action log. Game state can be saved to and loaded from JSON. The default save location is `data/last-save.json`; the GUI also supports selecting a save file. Automatic saving is performed after game turns.

### 4.4 Structured text and file manager
The structured-text module represents document elements and supports building and working with text structures. The CLI also includes a file-manager mode for browsing and editing files.

## 5. Graphical interface
The Windows Forms application is located in `GUI.App`. Its main window contains a character catalog with scrollable cards and a turn-based game area. Character cards show a portrait, name and statistics. The game interface allows the user to select characters, perform actions, review the log, save the game and load a previously saved JSON file.

## 6. Design patterns and principles
The project uses modular separation and object-oriented design. Implemented patterns across the solution include repository-based data access, command dispatch for CLI actions, builder-based structured text construction, and behavioral patterns documented in `BehavioralPatterns.md`. These approaches separate responsibilities and make individual components easier to test and extend.

## 7. Data files
- `data/characters.json`: persistent character catalog.
- `data/last-save.json`: default game save.
- `data/portraits`: local portrait cache.

The data directory should be kept alongside the application when moving it to another computer if saved data and cached images need to be retained.

## 8. Build, run and test
From the solution root:
```powershell
dotnet build
dotnet test Tests/Tests.csproj
dotnet run --project GUI.App/GUI.App.csproj
```
The GUI targets Windows and requires a Windows environment.

## 9. Publishing
Run `./publish.ps1` in PowerShell from the solution root. The script publishes a self-contained Windows x64 application to `publish/win-x64`. The main executable is `GUI.App.exe`. A .NET 10 SDK and Windows build environment are required to create the package; the target computer does not need a separately installed .NET Runtime when using the self-contained output.

## 10. Verification status
This repository contains the project source, tests and build instructions. The build and test commands are provided for local verification. A successful build or test run should only be claimed after running those commands in a suitable .NET 10/Windows environment.
