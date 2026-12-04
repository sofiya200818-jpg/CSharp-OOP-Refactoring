namespace Infra.WebApi;

/// <summary>Локальний кеш портретів: повторні запити використовують вже завантажений файл.</summary>
public sealed class CharacterImageCache
{
    private readonly HttpClient _http;
    private readonly string _cacheDirectory;

    public CharacterImageCache(string? cacheDirectory = null, HttpClient? httpClient = null)
    {
        _cacheDirectory = cacheDirectory ?? Path.Combine(Environment.CurrentDirectory, "data", "portraits");
        _http = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
    }

    public async Task<string> GetPortraitAsync(string characterId, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(characterId) || characterId.Contains('/') || characterId.Contains('\\'))
            throw new ArgumentException("Некоректний ID персонажа.", nameof(characterId));
        Directory.CreateDirectory(_cacheDirectory);
        string safeId = string.Concat(characterId.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) || c == '-' ? c : '-'));
        string destination = Path.Combine(_cacheDirectory, safeId + ".png");
        if (File.Exists(destination) && new FileInfo(destination).Length > 0) return destination;

        // API повертає портрет за адресою /characters/{id}/icon.
        byte[] image = await _http.GetByteArrayAsync($"https://genshin.jmp.blue/characters/{Uri.EscapeDataString(characterId)}/icon", cancellationToken);
        if (image.Length == 0) throw new InvalidDataException("API повернуло порожнє зображення.");
        string temporary = destination + ".tmp";
        await File.WriteAllBytesAsync(temporary, image, cancellationToken);
        File.Move(temporary, destination, true);
        return destination;
    }
}
