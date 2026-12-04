# CLI and modular structure

The command-line application is located in `Project/CLI`. It contains:
- `Program.cs` — startup and command loop
- `CommandParser` — parses user input
- `CommandRegistry` — stores registered commands
- `ICommand` — command contract
- `CommandContext` — shared services and repositories
- `Commands` — text and character command handlers
- `Presenter` — formats information for display

The CLI depends on `Core` modules and infrastructure abstractions.


```text
Project/CLI -> Core/Characters
           -> Core/Text
           -> Infra/Display
           -> Infra/Data
Infra/Data -> Core/Characters, Core/Text
```
