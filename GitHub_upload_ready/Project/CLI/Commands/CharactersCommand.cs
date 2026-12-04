using Game.Core.Characters;
using Game.Core.Items;
using Cli.App;
using Text.Core;
using Infra.WebApi;
using Game.Core.Engine;
using System.Text.Json;

namespace Cli.App.Commands;

public class CharactersCommand : ICommand
{
    public string Name => "chars";
    public string Description => "Команди роботи з персонажами та даними Genshin API";

    public void Execute(string[] args, CommandContext context)
    {
        if (args.Length == 0)
        {
            context.Display.WriteLine("Команди: create, ls, add, act, api-characters, api-weapons, create-api <id>, portrait <id>, equip-api <id>, status, game start <персонаж1> <персонаж2> | game load <файл>");
            return;
        }

        switch (args[0].ToLowerInvariant())
        {
            case "create": Create(context); break;
            case "ls": List(context); break;
            case "info": ShowCharacterInfo(args.Skip(1).ToArray(), context); break;
            case "add": Add(args.Skip(1).ToArray(), context); break;
            case "act": Act(args.Skip(1).ToArray(), context); break;
            case "api-characters": RunApi(context, ListApiCharactersAsync); break;
            case "api-weapons": RunApi(context, ListApiWeaponsAsync); break;
            case "portrait": if (args.Length < 2) context.Display.WriteLine("Використання: portrait <id>"); else RunApi(context, async _ => { var cache = new CharacterImageCache(); var path = await cache.GetPortraitAsync(args[1]); context.Display.WriteLine($"Портрет збережено: {path}"); }); break;
            case "create-api": if (args.Length < 2) context.Display.WriteLine("Використання: create-api <id>"); else RunApi(context, c => CreateApiCharacterAsync(args[1], c)); break;
            case "equip-api": if (args.Length < 2) context.Display.WriteLine("Використання: equip-api <id зброї>"); else RunApi(context, c => EquipApiWeaponAsync(args[1], c)); break;
            case "status": ShowStatus(context); break;
            case "play": Play(args.Skip(1).ToArray(), context); break;
            case "game": RunTurnBased(args.Skip(1).ToArray(), context); break;
            default: context.Display.WriteLine("Невідома команда."); break;
        }
    }

    private static void Create(CommandContext context)
    {
        string type = context.Display.ReadLine("Тип персонажа (rabbit/wolf): ").Trim();
        string name = context.Display.ReadLine("Ім'я персонажа: ").Trim();
        if (string.IsNullOrWhiteSpace(name)) { context.Display.WriteLine("Ім'я не може бути порожнім."); return; }
        Character? character = type.ToLowerInvariant() switch { "rabbit" => new Rabbit(name), "wolf" => new Wolf(name), _ => null };
        if (character is null) { context.Display.WriteLine("Невідомий тип персонажа."); return; }
        context.Characters.Add(character);
        context.Display.WriteLine($"Створено персонажа {name}.");
    }

    private static void List(CommandContext context)
    {
        if (context.Characters.GetAll().Count == 0) { context.Display.WriteLine("Персонажів ще немає."); return; }
        context.Presenter.ShowCharacters(context.Characters.GetAll());
    }

    private static void ShowCharacterInfo(string[] args, CommandContext context)
    {
        if (args.Length == 0 || !context.Characters.TryGet(args[0], out Character? character))
        {
            context.Display.WriteLine("Використання: info <ім'я персонажа>");
            return;
        }
        string graphic = character is Rabbit ? "graphics/rabbit.png" : character is Wolf ? "graphics/wolf.png" : "не вказано";
        context.Display.WriteLine($"Ім'я: {character.Name}");
        context.Display.WriteLine($"Тип: {character.GetType().Name}");
        context.Display.WriteLine($"Здоров'я: {character.Health}; броня: {character.Armor}; атака: {character.AttackPower}");
        context.Display.WriteLine($"Графіка: {graphic}");
    }

    private static void Add(string[] args, CommandContext context)
    {
        if (args.Length == 0 || !context.Characters.TryGet(args[0], out Character? character))
        { context.Display.WriteLine("Використання: add <ім'я персонажа>"); return; }
        string item = context.Display.ReadLine("Предмет (magic-sword): ").Trim();
        if (item.Equals("magic-sword", StringComparison.OrdinalIgnoreCase))
        { character!.Equip(new MagicSword()); context.Display.WriteLine("Предмет додано."); }
        else context.Display.WriteLine("Невідомий предмет.");
    }

    private static void Act(string[] args, CommandContext context)
    {
        if (args.Length < 3) { context.Display.WriteLine("Використання: act attack|heal|ability <актор> <ціль>"); return; }
        if (!context.Characters.TryGet(args[1], out Character? actor) || !context.Characters.TryGet(args[2], out Character? target))
        { context.Display.WriteLine("Персонажа не знайдено."); return; }
        switch (args[0].ToLowerInvariant())
        {
            case "attack": actor!.Attack(target!); break;
            case "heal": if (int.TryParse(context.Display.ReadLine("Кількість відновлення здоров'я: "), out int amount)) actor!.Heal(amount); else context.Display.WriteLine("Некоректне число."); break;
            case "ability": actor!.UseAbility(target!); break;
            default: context.Display.WriteLine("Невідома дія."); break;
        }
    }

    private static void RunApi(CommandContext context, Func<CommandContext, Task> action)
    {
        try { action(context).GetAwaiter().GetResult(); }
        catch (HttpRequestException ex) { context.Display.WriteLine($"Помилка запиту до API: {ex.Message}"); }
        catch (TaskCanceledException) { context.Display.WriteLine("Час очікування відповіді API вичерпано."); }
        catch (Exception ex) { context.Display.WriteLine($"Не вдалося виконати операцію: {ex.Message}"); }
    }

    private static async Task ListApiCharactersAsync(CommandContext context)
    {
        var ids = await context.Api.GetCharacterIdsAsync();
        context.Display.WriteLine("Персонажі у віддаленій базі:");
        foreach (var id in ids) context.Display.WriteLine($"- {id}");
        context.Display.WriteLine($"Усього: {ids.Count}. Для імпорту: create-api <id>.");
    }

    private static async Task ListApiWeaponsAsync(CommandContext context)
    {
        var ids = await context.Api.GetWeaponIdsAsync();
        context.Display.WriteLine("Зброя у віддаленій базі:");
        foreach (var id in ids) context.Display.WriteLine($"- {id}");
    }

    private static async Task CreateApiCharacterAsync(string id, CommandContext context)
    {
        ApiCharacter data = await context.Api.GetCharacterAsync(id);
        var character = new GenshinCharacter(data.Id, data.Name, data.Description, data.Element,
            data.WeaponType, data.Rarity, data.Abilities);
        context.Characters.Add(character);
        CharacterCatalogItem view = CharacterCatalogMapper.ToViewModel(data);
        context.Display.WriteLine($"Створено {character.Name} ({character.Element}), рідкість: {character.Rarity}★.");
        context.Display.WriteLine($"Підготовлено для GUI: {view.Name} | {view.Element} | {view.WeaponType} | {view.ImageUrl}");
    }

    private static async Task EquipApiWeaponAsync(string id, CommandContext context)
    {
        var characters = context.Characters.GetAll();
        if (characters.Count == 0) { context.Display.WriteLine("Спочатку створіть персонажа командою create-api <id>."); return; }
        ApiWeapon data = await context.Api.GetWeaponAsync(id);
        Character character = characters.Last();
        character.Equip(new ApiWeaponEquipment(data.Id, data.Name, data.Description, data.WeaponType, data.Rarity));
        context.Display.WriteLine($"Зброю {data.Name} екіпіровано персонажу {character.Name}.");
    }


    /// <summary>Starts a game with two selected catalog characters and persists the final state.</summary>
    private static void Play(string[] args, CommandContext context)
    {
        if (args.Length < 2)
        {
            context.Display.WriteLine("Використання: play <ім'я першого персонажа> <ім'я другого персонажа>");
            context.Display.WriteLine("Доступні персонажі:");
            foreach (var item in context.Characters.GetAll()) context.Display.WriteLine($"- {item.Name}");
            return;
        }
        if (!context.Characters.TryGet(args[0], out Character? first) ||
            !context.Characters.TryGet(args[1], out Character? second))
        {
            context.Display.WriteLine("Не вдалося знайти обох персонажів у каталозі.");
            return;
        }
        if (ReferenceEquals(first, second))
        {
            context.Display.WriteLine("Для гри потрібно обрати двох різних персонажів.");
            return;
        }

        var game = new Game();
        game.AddCharacter(first!);
        game.AddCharacter(second!);
        game.Run();

        string resultDirectory = Path.Combine(Environment.CurrentDirectory, "data");
        Directory.CreateDirectory(resultDirectory);
        string resultPath = Path.Combine(resultDirectory, "game-results.json");
        var result = new
        {
            Date = DateTimeOffset.Now,
            Characters = new[]
            {
                new { first!.Name, first.Health, first.Armor, first.AttackPower, first.IsAlive },
                new { second!.Name, second.Health, second.Armor, second.AttackPower, second.IsAlive }
            }
        };
        File.WriteAllText(resultPath, JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
        context.Display.WriteLine($"Результат гри збережено: {resultPath}");
    }

    /// <summary>Інтерактивний покроковий режим із журналом та збереженням стану.</summary>
    private static void RunTurnBased(string[] args, CommandContext context)
    {
        try
        {
            TurnBasedGame game;
            if (args.Length > 0 && args[0].Equals("load", StringComparison.OrdinalIgnoreCase))
            {
                string path = args.Length > 1 ? args[1] : TurnBasedGame.LastSavePath;
                GameSaveData save = TurnBasedGame.LoadAsync(path).GetAwaiter().GetResult();
                if (!context.Characters.TryGet(save.FirstCharacter, out Character? first) ||
                    !context.Characters.TryGet(save.SecondCharacter, out Character? second))
                { context.Display.WriteLine("Для відновлення потрібні обидва персонажі в каталозі."); return; }
                game = TurnBasedGame.Restore(save, first!, second!);
                context.Display.WriteLine($"Гру завантажено. Хід {game.Turn}.");
            }
            else
            {
                if (args.Length < 3 || !args[0].Equals("start", StringComparison.OrdinalIgnoreCase))
                { context.Display.WriteLine("Використання: game start <ім'я1> <ім'я2> | game load [файл]"); return; }
                if (!context.Characters.TryGet(args[1], out Character? first) ||
                    !context.Characters.TryGet(args[2], out Character? second))
                { context.Display.WriteLine("Персонажа не знайдено. Спочатку додайте його до каталогу."); return; }
                game = new TurnBasedGame(first!, second!);
            }

            context.Display.WriteLine("Команди бою: attack, ability, heal, defend, status, history, save [файл], exit");
            while (!game.IsFinished)
            {
                context.Display.WriteLine($"\nХід {game.Turn}. Зараз ходить: {game.CurrentPlayer.Name}. Ціль: {game.CurrentTarget.Name}.");
                context.Display.WriteLine($"{game.Players[0].Name}: HP {game.Players[0].Health}, броня {game.Players[0].Armor} | {game.Players[1].Name}: HP {game.Players[1].Health}, броня {game.Players[1].Armor}");
                string input = context.Display.ReadLine("Дія> ").Trim();
                if (input.Equals("exit", StringComparison.OrdinalIgnoreCase)) break;
                if (input.Equals("status", StringComparison.OrdinalIgnoreCase)) continue;
                if (input.Equals("history", StringComparison.OrdinalIgnoreCase))
                { foreach (var entry in game.History) context.Display.WriteLine($"#{entry.Turn} {entry.Actor}: {entry.Action} → {entry.Result}"); continue; }
                if (input.StartsWith("save", StringComparison.OrdinalIgnoreCase))
                {
                    string[] parts = input.Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
                    string path = parts.Length > 1 ? parts[1] : TurnBasedGame.LastSavePath;
                    TurnBasedGame.SaveAsync(game, path).GetAwaiter().GetResult();
                    context.Display.WriteLine($"Гру збережено: {path}"); continue;
                }
                if (!Enum.TryParse<GameAction>(input, true, out var action))
                { context.Display.WriteLine("Невідома дія. Введіть attack, ability, heal, defend, history, save або exit."); continue; }
                context.Display.WriteLine(game.Perform(action));
                TurnBasedGame.SaveAsync(game, TurnBasedGame.LastSavePath).GetAwaiter().GetResult();
            }
            if (game.IsFinished) context.Display.WriteLine($"Переможець: {game.Players.First(p => p.IsAlive).Name}!");
            TurnBasedGame.SaveAsync(game, TurnBasedGame.LastSavePath).GetAwaiter().GetResult();
            context.Display.WriteLine("Останній стан автоматично збережено в data/last-save.json.");
        }
        catch (Exception ex) { context.Display.WriteLine($"Помилка гри: {ex.Message}"); }
    }

    private static void ShowStatus(CommandContext context)
    {
        var characters = context.Characters.GetAll();
        if (characters.Count == 0) { context.Display.WriteLine("Персонажів ще немає."); return; }
        foreach (var character in characters)
        {
            var builder = new TextBuilder()
                .AddHeading($"Стан персонажа: {character.Name}", 1)
                .AddParagraph($"Здоров'я: {character.Health}; броня: {character.Armor}; атака: {character.AttackPower}; живий: {character.IsAlive}.")
                .AddParagraph($"Екіпірований предмет: {character.EquippedItem?.Name ?? "немає"}.");
            if (character is GenshinCharacter genshin)
            {
                builder.AddParagraph($"Елемент: {genshin.Element}; тип зброї: {genshin.WeaponType}; рідкість: {genshin.Rarity}★.")
                    .AddParagraph($"Опис: {genshin.Description}");
                foreach (var ability in genshin.Abilities.Take(5)) builder.AddParagraph($"Здібність: {ability}");
            }
            context.Presenter.ShowDocument(builder.Build());
        }
    }
}
