namespace Infra.WebApi;

/// <summary>Нормалізовані дані персонажа, отримані із зовнішнього API.</summary>
public sealed record ApiCharacter(
    string Id,
    string Name,
    string Description,
    string Element,
    string WeaponType,
    int Rarity,
    IReadOnlyList<string> Abilities);

/// <summary>Нормалізовані дані зброї, отримані із зовнішнього API.</summary>
public sealed record ApiWeapon(
    string Id,
    string Name,
    string Description,
    string WeaponType,
    int Rarity);

public interface IGameDataClient
{
    Task<IReadOnlyList<string>> GetCharacterIdsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<string>> GetWeaponIdsAsync(CancellationToken cancellationToken = default);
    Task<ApiCharacter> GetCharacterAsync(string id, CancellationToken cancellationToken = default);
    Task<ApiWeapon> GetWeaponAsync(string id, CancellationToken cancellationToken = default);
}


/// <summary>Підготовлена модель персонажа для майбутнього графічного інтерфейсу.</summary>
public sealed record CharacterCatalogItem(
    string Id, string Name, string Description, string Element, string WeaponType,
    int Rarity, IReadOnlyList<string> Abilities, string ImageUrl);

public static class CharacterCatalogMapper
{
    public static CharacterCatalogItem ToViewModel(ApiCharacter character) => new(
        character.Id, character.Name, character.Description, character.Element,
        character.WeaponType, character.Rarity, character.Abilities,
        $"https://genshin.jmp.blue/characters/{Uri.EscapeDataString(character.Id)}/card");
}
