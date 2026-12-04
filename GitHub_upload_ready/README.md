# CSharp OOP Refactoring — Genshin API та покрокова гра

## Запуск

```powershell
dotnet run --project Project/CLI/Project.CLI.csproj -- chars
```

## Каталог та API

```text
api-characters
create-api amber
api-weapons
equip-api favonius-warbow
ls
info Amber
```

`create-api <id>` потребує доступу до Інтернету. Дані каталогу зберігаються у `data/characters.json`.

## Покрокова гра

```text
game start Amber Rabbit
```

Під час бою введіть `attack`, `ability`, `heal`, `defend`, `status`, `history`, `save` або `exit`.

Продовжити збережену гру:

```text
game load
```

Стан гри зберігається у `data/last-save.json`.

## Тести

```powershell
dotnet test Tests/Tests.csproj
```

Докладні правила гри, формули та опис API наведені у `BUSINESS_COMPONENT_DESIGN.md`.


## Графічний додаток (Windows)

Графічна оболонка розташована в `GUI.App` та побудована на Windows Forms для .NET 10 (`net10.0-windows`). Вона містить каталог персонажів і вкладку покрокової гри.

Для запуску з вихідного коду на Windows виконайте:

```powershell
dotnet run --project GUI.App/GUI.App.csproj
```

Для створення готової автономної збірки Windows x64 виконайте у PowerShell:

```powershell
.\publish.ps1
```

Або скористайтеся командою `dotnet publish`, наведеною у `BUILD_AND_RUN_UA.md`. Результат буде в `publish/win-x64`; запускати потрібно `GUI.App.exe`. Self-contained збірка містить .NET Runtime. Для збірки потрібен .NET 10 SDK, а для імпорту персонажів і портретів — Інтернет. Дані користувача зберігаються в папці `data`, яку слід залишати поруч із програмою та переносити разом із нею.
