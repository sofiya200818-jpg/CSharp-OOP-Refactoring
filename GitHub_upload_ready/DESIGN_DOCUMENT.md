# Design Document — Game and Structured Text Console Application

## 1. Purpose
The project is a modular C# console application that combines a character catalog, a small turn-based game, structured-text editing, and a file manager. The CLI is the entry point for selecting a working area and issuing commands without restarting the process.

## 2. Technology
- C# / .NET 10
- Console input/output
- JSON files for persistent character catalog and game results
- Existing modular projects: `Core/Characters`, `Core/Text`, `Infra/Data`, `Infra/Display`, `Infra/WebApi`, `Project/CLI`

## 3. Solution structure
- `Core/Characters` — character model, combat behavior, equipment, game engine.
- `Core/Text` — structured text nodes and text builder.
- `Infra/Data` — repository interfaces and implementations. `JsonCharacterRepository` persists supported character types.
- `Infra/Display` — console display abstraction.
- `Infra/WebApi` — optional remote game-data client.
- `Project/CLI` — command parser, command registry, command context, presenters and commands.
- `Tests` — automated tests for core functionality, repositories and CLI helpers.

The CLI uses `ICommand` implementations registered in `CommandRegistry`. `CommandContext` provides shared repositories, display, presenter and API client. This keeps command routing separate from domain logic.

## 4. Console interface
At startup the user selects one of three modes: `chars`, `text` or `files`. The mode can be entered interactively or passed as the first command-line argument. Once selected, the application stays in a read/execute loop until `exit` is entered. `help` prints commands for the active mode. `CommandParser` supports quoted arguments and reports malformed input without terminating the process.

### 4.1 Character catalog (`chars`)
- `ls` — lists all saved characters and their main combat statistics.
- `create` — starts a dialogue: choose `rabbit` or `wolf`, then enter a name. The character is stored in the JSON catalog.
- `info <name>` — shows type, statistics and a relative path to the character graphic (`graphics/rabbit.png` or `graphics/wolf.png`). These are asset locations to be populated with image files in the project.
- `status` — displays detailed character state using the structured-text presenter.
- `add <name>` — offers equipment selection and equips the supported magic sword.
- `act attack|heal|ability <actor> <target>` — performs an action using two catalog characters.
- `api-characters`, `api-weapons`, `create-api <id>`, `equip-api <id>` — optional commands using the remote data API.

`JsonCharacterRepository` loads the catalog from `data/characters.json` when the CLI starts and writes it after a new character is added. The JSON record stores the character name and supported type so the correct class can be reconstructed on the next run.

### 4.2 Text game
- `play <character1> <character2>` — checks that two different catalog characters exist, creates a game, adds both characters and runs the existing default scenario.
- `act ...` — supports individual combat actions between catalog characters.
- After a game, the final statistics and timestamp are saved to `data/game-results.json`.

The game engine remains in `Core/Characters/Engine`; the CLI only selects participants and starts it. This avoids duplicating game rules in the console layer.

### 4.3 Additional topic — file manager
- `ls` — displays the current directory contents.
- `pwd` — prints the current directory.
- `cd <path>` — changes directory.
- `open <file>` / `show` — opens and displays a file.
- `edit` — enters a line-based editing mode.
- `close` — closes the current file.

The file manager runs inside the same CLI process. Its commands are delegated to `FileManagerApplication` and `FileManagerCommand`.

### 4.4 Structured text mode (`text`)
The existing text command supports navigating the document tree, printing it, adding containers and leaves, and removing nodes. It is retained as a separate mode so the character and file-manager interfaces do not become coupled to text editing.

## 5. Main interaction flow
1. Start the CLI.
2. Select `chars`, `text` or `files`.
3. Enter `help` to see available commands.
4. Execute commands; invalid input produces an error message and returns to the prompt.
5. Enter `exit` to leave the application.

## 6. Design decisions
- **Command pattern:** each mode is represented by an `ICommand` implementation and registered centrally.
- **Repository pattern:** character persistence is hidden behind `ICharacterRepository`.
- **Presenter:** formats domain objects for console output.
- **Separation of concerns:** domain rules stay in Core; CLI parses input and calls application/domain services; infrastructure handles persistence and external API calls.
- **Graceful errors:** invalid commands, missing characters and API failures are reported to the user without crashing the command loop.

## 7. Data files
- `data/characters.json` — user-created and API-imported character catalog records supported by the repository.
- `data/game-results.json` — latest game result snapshot.

The `graphics` paths shown by the catalog are relative asset references. Add the corresponding image files to that folder when graphic assets are available.

## 8. Build and test
From the solution root:
```bash
dotnet build
dotnet test
```
Run the console application:
```bash
dotnet run --project Project/CLI/Project.CLI.csproj -- chars
```
Replace `chars` with `text` or `files` to select another mode.


## 9. Графічна оболонка та розгортання

Для Windows-клієнта додано окремий проєкт `GUI.App` на Windows Forms (`net10.0-windows`). Головне вікно містить вкладку каталогу з прокручуваними картками персонажів і вкладку текстової покрокової гри. Картки показують портрет, ім'я та характеристики персонажа. Імпорт і портрети використовують наявні `GenshinApiClient` та `CharacterImageCache`. Ігрова вкладка дозволяє вибрати двох персонажів, виконувати дії кнопками, переглядати журнал, зберігати гру у JSON та завантажувати вибраний файл. Після кожного ходу виконується автоматичне збереження.

### Збірка для користувача

Для розгортання передбачено self-contained публікацію для Windows x64. Команда `dotnet publish GUI.App/GUI.App.csproj -c Release -r win-x64 --self-contained true` формує готовий застосунок разом із потрібним .NET Runtime. У проєкті додано PowerShell-скрипт `publish.ps1`, який виконує публікацію в `publish/win-x64`. Основний виконуваний файл — `GUI.App.exe`.

Для створення збірки потрібен .NET 10 SDK та Windows-середовище. На комп'ютері кінцевого користувача окреме встановлення .NET Runtime не потрібне для self-contained збірки. Доступ до Інтернету потрібен для завантаження персонажів і портретів із Genshin API. Дані каталогу, останній сейв і кеш портретів розташовуються в папці `data` поруч із робочою директорією програми; цю папку потрібно зберігати між запусками та копіювати разом із програмою під час перенесення. Докладна інструкція наведена у `BUILD_AND_RUN_UA.md`.
