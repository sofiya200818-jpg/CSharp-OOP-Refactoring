using System.Text.Json;
using Game.Core.Characters;

namespace Game.Core.Engine;

/// <summary>Можливі дії гравця у покроковому бою.</summary>
public enum GameAction { Attack, Ability, Heal, Defend }

/// <summary>Один запис історії бою.</summary>
public sealed record GameLogEntry(int Turn, string Actor, string Action, string Target, string Result, DateTimeOffset Time);

/// <summary>Дані, необхідні для відновлення гри після перезапуску.</summary>
public sealed record SavedCharacterState(string Name, string Type, int Health, int Armor, int AttackPower);
public sealed record GameSaveData(string FirstCharacter, string SecondCharacter, int ActivePlayer,
    int Turn, List<GameLogEntry> History, SavedCharacterState FirstState, SavedCharacterState SecondState);

/// <summary>
/// Покрокова бізнес-логіка. Гравці ходять по черзі; гра завершується, коли один персонаж втрачає все здоров'я.
/// Звичайна атака: max(1, сила атаки - броня цілі). Лікування: +20 HP, максимум 120.
/// Захист: +5 броні. Спеціальна здібність використовує правила конкретного персонажа.
/// </summary>
public sealed class TurnBasedGame
{
    private readonly Character[] _players;
    private readonly List<GameLogEntry> _history = new();
    private int _activePlayer;
    private int _turn = 1;

    public IReadOnlyList<Character> Players => _players;
    public IReadOnlyList<GameLogEntry> History => _history.AsReadOnly();
    public Character CurrentPlayer => _players[_activePlayer];
    public Character CurrentTarget => _players[1 - _activePlayer];
    public int Turn => _turn;
    public bool IsFinished => _players.Any(p => !p.IsAlive);

    public TurnBasedGame(Character first, Character second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        if (ReferenceEquals(first, second)) throw new ArgumentException("Для гри потрібні два різні персонажі.");
        _players = new[] { first, second };
    }

    public string Perform(GameAction action)
    {
        if (IsFinished) throw new InvalidOperationException("Гра вже завершена.");
        Character actor = CurrentPlayer;
        Character target = CurrentTarget;
        int beforeHealth = target.Health;
        int beforeActorHealth = actor.Health;
        switch (action)
        {
            case GameAction.Attack: actor.Attack(target); break;
            case GameAction.Ability: actor.UseAbility(target); break;
            case GameAction.Heal: actor.Heal(20); break;
            case GameAction.Defend: actor.Defend(5); break;
            default: throw new ArgumentOutOfRangeException(nameof(action));
        }

        string result = action switch
        {
            GameAction.Attack or GameAction.Ability => $"{target.Name}: HP {beforeHealth} → {target.Health}",
            GameAction.Heal => $"{actor.Name}: HP {beforeActorHealth} → {actor.Health}",
            GameAction.Defend => $"{actor.Name}: броня тепер {actor.Armor}",
            _ => string.Empty
        };
        _history.Add(new GameLogEntry(_turn, actor.Name, action.ToString(),
            action is GameAction.Attack or GameAction.Ability ? target.Name : actor.Name,
            result, DateTimeOffset.Now));
        _activePlayer = 1 - _activePlayer;
        _turn++;
        return result;
    }

    public GameSaveData CreateSave() => new(
        _players[0].Name, _players[1].Name, _activePlayer, _turn, _history.ToList(),
        Snapshot(_players[0]), Snapshot(_players[1]));

    public static TurnBasedGame Restore(GameSaveData data, Character first, Character second)
    {
        var game = new TurnBasedGame(first, second);
        first.RestoreCombatState(data.FirstState.Health, data.FirstState.Armor, data.FirstState.AttackPower);
        second.RestoreCombatState(data.SecondState.Health, data.SecondState.Armor, data.SecondState.AttackPower);
        game._activePlayer = Math.Clamp(data.ActivePlayer, 0, 1);
        game._turn = Math.Max(1, data.Turn);
        game._history.AddRange(data.History ?? new List<GameLogEntry>());
        return game;
    }

    private static SavedCharacterState Snapshot(Character c) => new(c.Name,
        c is Rabbit ? "rabbit" : c is Wolf ? "wolf" : c is GenshinCharacter ? "genshin" : c.GetType().Name,
        c.Health, c.Armor, c.AttackPower);

    public static string LastSavePath => Path.Combine(Environment.CurrentDirectory, "data", "last-save.json");

    /// <summary>Зберігає гру; типовий файл є останнім автоматичним збереженням.</summary>
    public static async Task SaveAsync(TurnBasedGame game, string? path = null, CancellationToken ct = default)
    {
        path ??= LastSavePath;
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(game.CreateSave(), options);
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory)) Directory.CreateDirectory(directory);
        await File.WriteAllTextAsync(path, json, ct);
    }

    public static async Task<GameSaveData> LoadAsync(string path, CancellationToken ct = default)
    {
        if (!File.Exists(path)) throw new FileNotFoundException("Файл збереження не знайдено.", path);
        string json = await File.ReadAllTextAsync(path, ct);
        return JsonSerializer.Deserialize<GameSaveData>(json)
            ?? throw new InvalidDataException("Файл збереження має некоректний формат.");
    }
}
