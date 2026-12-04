using Game.Core.Characters;
using Game.Core.Engine;
using Xunit;

public class BehavioralPatternTests
{
    [Fact]
    public void Observer_ReceivesCharacterAction()
    {
        var rabbit = new Rabbit("Rabbit");
        string? observed = null;
        rabbit.ActionPerformed += message => observed = message;
        rabbit.Heal(5);
        Assert.Contains("healed", observed);
    }

    [Fact]
    public void Strategy_DefaultScenarioCanBeCreated()
    {
        IGameScenario scenario = new DefaultGameScenario();
        Assert.NotNull(scenario);
    }

    [Fact]
    public void TemplateMethod_ExecutesAttackTurn()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        new BasicCharacterTurn().Execute(rabbit, wolf);
        Assert.True(wolf.Health < 115);
    }
}
