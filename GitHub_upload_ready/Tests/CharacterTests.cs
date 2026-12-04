using Game.Core.Characters;
using Xunit;
namespace Tests;
public class CharacterTests
{
    [Fact]
    public void RabbitAndWolf_HaveExpectedStartingStats()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        Assert.Equal(95, rabbit.Health);
        Assert.Equal(5, rabbit.Armor);
        Assert.Equal(10, rabbit.AttackPower);
        Assert.Equal(115, wolf.Health);
        Assert.Equal(10, wolf.Armor);
        Assert.Equal(15, wolf.AttackPower);
    }

    [Fact]
    public void Attack_ReducesTargetHealthByDamageAfterArmor()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        rabbit.Attack(wolf);
        Assert.Equal(114, wolf.Health);
    }

    [Fact]
    public void RabbitAbility_DealsAbilityDamage()
    {
        var rabbit = new Rabbit("Rabbit");
        var wolf = new Wolf("Wolf");
        rabbit.UseAbility(wolf);
        Assert.Equal(100, wolf.Health);
    }

    [Fact]
    public void WolfAbility_IncreasesArmor()
    {
        var wolf = new Wolf("Wolf");
        wolf.UseAbility(new Rabbit("Rabbit"));
        Assert.Equal(20, wolf.Armor);
    }

    [Fact]
    public void Heal_DoesNotExceedMaximumHealth()
    {
        var rabbit = new Rabbit("Rabbit");
        rabbit.ReceiveAbilityDamage(10, "Test");
        rabbit.Heal(1000);
        Assert.Equal(120, rabbit.Health);
    }
}
