using Game.Core.Characters;
using Game.Core.Engine;
using Infra.WebApi;
using Xunit;

namespace Tests;

public class GameBusinessTests
{
    [Fact]
    public void TurnBasedGame_AlternatesPlayersAndStoresHistory()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        var game = new TurnBasedGame(rabbit, wolf);
        Assert.Equal("Rabbit", game.CurrentPlayer.Name);
        game.Perform(GameAction.Attack);
        Assert.Equal("Wolf", game.CurrentPlayer.Name);
        Assert.Single(game.History);
        Assert.Equal(2, game.Turn);
    }

    [Fact]
    public void TurnBasedGame_HealAndDefendApplyExpectedRules()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        var game = new TurnBasedGame(rabbit, wolf);
        game.Perform(GameAction.Heal);
        Assert.Equal(115, rabbit.Health); // здоров'я не може перевищувати поточний максимум 120
        game.Perform(GameAction.Defend);
        Assert.Equal(15, wolf.Armor);
    }

    [Fact]
    public void TurnBasedGame_SaveAndRestoreKeepsTurnAndStats()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        var game = new TurnBasedGame(rabbit, wolf);
        game.Perform(GameAction.Attack);
        var save = game.CreateSave();
        var restoredRabbit = new Rabbit("Rabbit");
        var restoredWolf = new Wolf("Wolf");
        var restored = TurnBasedGame.Restore(save, restoredRabbit, restoredWolf);
        Assert.Equal(game.Turn, restored.Turn);
        Assert.Equal(game.CurrentPlayer.Name, restored.CurrentPlayer.Name);
        Assert.Equal(wolf.Health, restoredWolf.Health);
        Assert.Single(restored.History);
    }

    [Fact]
    public void CharacterCatalogMapper_PreparesApiDataForUi()
    {
        var data = new ApiCharacter("amber", "Amber", "Outrider", "Pyro", "Bow", 4, new[] { "Skill" });
        var view = CharacterCatalogMapper.ToViewModel(data);
        Assert.Equal("Amber", view.Name);
        Assert.Equal("Pyro", view.Element);
        Assert.Contains("amber", view.ImageUrl);
    }
}
