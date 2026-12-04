
using Game.Core.Characters;
using Game.Core.Engine;

Game.Core.Engine.Game game = new();

game.AddCharacter(new Rabbit("Rabbit"));
game.AddCharacter(new Wolf("Wolf"));

game.Run();