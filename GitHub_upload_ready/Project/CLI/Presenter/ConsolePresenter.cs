using Infra.Display;
using Game.Core.Characters;
using Text.Core;

namespace Cli.App.Presenter;

/// <summary>Формує представлення даних перед передаванням їх на Display.</summary>
public sealed class ConsolePresenter
{
    private readonly IDisplay _display;
    public ConsolePresenter(IDisplay display) => _display = display;
    public void ShowCharacters(IEnumerable<Character> characters)
    {
        foreach (var c in characters)
        {
            string graphic = c switch
            {
                Rabbit => "graphics/rabbit.png",
                Wolf => "graphics/wolf.png",
                _ => "не вказано"
            };
            _display.WriteLine($"{c.Name}: HP={c.Health}, Armor={c.Armor}, Attack={c.AttackPower}, Alive={c.IsAlive}, графіка: {graphic}");
        }
    }
    public void ShowDocument(StructuredText document) => _display.WriteLine(document.Render());
}
