using System.Net;
using System.Text;
using Game.Core.Characters;
using Game.Core.Items;
using Infra.WebApi;
using Xunit;

namespace Tests;

public class GenshinApiTests
{
    [Fact]
    public async Task Client_ReadsCharacterList()
    {
        var client = CreateClient("[\"amber\",\"albedo\"]");
        var ids = await client.GetCharacterIdsAsync();
        Assert.Equal(new[] { "amber", "albedo" }, ids);
    }

    [Fact]
    public async Task Client_MapsCharacterJsonToDto()
    {
        const string json = """{"name":"Amber","description":"Outrider","vision":"Pyro","weapon":"Bow","rarity":4,"skillTalents":[{"name":"Sharpshooter","description":"A precise shot."}]}""";
        var client = CreateClient(json);
        var character = await client.GetCharacterAsync("amber");
        Assert.Equal("Amber", character.Name);
        Assert.Equal("Pyro", character.Element);
        Assert.Equal(4, character.Rarity);
        Assert.Contains(character.Abilities, x => x.Contains("Sharpshooter"));
    }

    [Fact]
    public async Task Client_MapsWeaponJsonToDto()
    {
        const string json = """{"name":"Favonius Warbow","description":"A bow.","type":"Bow","rarity":4}""";
        var client = CreateClient(json);
        var weapon = await client.GetWeaponAsync("favonius-warbow");
        Assert.Equal("Favonius Warbow", weapon.Name);
        Assert.Equal("Bow", weapon.WeaponType);
        Assert.Equal(4, weapon.Rarity);
    }

    [Fact]
    public async Task Client_RejectsInvalidId()
    {
        var client = CreateClient("[]");
        await Assert.ThrowsAsync<ArgumentException>(() => client.GetCharacterAsync("../invalid"));
    }

    [Fact]
    public void ApiCharacter_MapsRarityToPlayableStats()
    {
        var character = new GenshinCharacter("amber", "Amber", "Outrider", "Pyro", "Bow", 4,
            new[] { "Sharpshooter" });
        Assert.Equal("Pyro", character.Element);
        Assert.Equal(4, character.Rarity);
        Assert.True(character.Health > 0);
        Assert.True(character.AttackPower > 0);
        Assert.Contains("Sharpshooter", character.Abilities);
    }

    [Fact]
    public void ApiWeapon_ImprovesCharacterStats()
    {
        var character = new GenshinCharacter("amber", "Amber", "Outrider", "Pyro", "Bow", 4);
        int attackBefore = character.AttackPower;
        character.Equip(new ApiWeaponEquipment("favonius-warbow", "Favonius Warbow", "A bow", "Bow", 4));
        Assert.True(character.AttackPower > attackBefore);
        Assert.Equal("Favonius Warbow", character.EquippedItem?.Name);
    }

    private static GenshinApiClient CreateClient(string responseBody)
    {
        var handler = new StubHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(responseBody, Encoding.UTF8, "application/json")
        });
        return new GenshinApiClient(new HttpClient(handler) { BaseAddress = new Uri("https://unit.test/") });
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(responseFactory(request));
    }
}
