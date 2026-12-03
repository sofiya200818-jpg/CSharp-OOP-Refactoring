# CSharp OOP Refactoring — Genshin API, character cache and turn-based game

## Overview
A modular C#/.NET solution containing a character catalog, turn-based game, structured-text tools, file manager, external Genshin API integration, portrait cache, JSON persistence, and a Windows Forms GUI.

## Requirements
- .NET 10 SDK
- Windows for the Windows Forms GUI and the `publish.ps1` script
- Internet connection for importing remote character data and portraits

## Run the GUI
From the solution root on Windows:
```powershell
dotnet run --project GUI.App/GUI.App.csproj
```

## Publish a standalone Windows build
```powershell
.\publish.ps1
```
The script publishes a self-contained Windows x64 build to `publish/win-x64`. Run `GUI.App.exe` from that folder. A .NET Runtime installation is not required on the target PC for a self-contained build.

## Run the CLI
```powershell
dotnet run --project Project/CLI/Project.CLI.csproj -- chars
```
Available modes include `chars`, `text`, and `files`.

## Tests
```powershell
dotnet test Tests/Tests.csproj
```

## Data and persistence
- Character catalog: `data/characters.json`
- Last game save: `data/last-save.json`
- Portrait cache: `data/portraits`

Keep the `data` directory when moving the application if you want to preserve the catalog, saved game and cached portraits.

## Documentation
- [Design document](DESIGN_DOCUMENT.md)
- [Build and run instructions](BUILD_AND_RUN_UA.md)
- [Business component design](BUSINESS_COMPONENT_DESIGN.md)
- [Modular architecture](ModularArchitecture.md)
- [Practical work explanation (Ukrainian)](PRACTICAL_EXPLANATION_UA.md)
