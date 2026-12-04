using Infra.Data;
using Infra.Display;
using Infra.WebApi;
using Cli.App.Presenter;

namespace Cli.App;

public class CommandContext
{
    public IDisplay Display { get; }
    public ICharacterRepository Characters { get; }
    public IDocumentRepository Documents { get; }
    public ConsolePresenter Presenter { get; }
    public IGameDataClient Api { get; }

    public CommandContext(IDisplay? display = null, ICharacterRepository? characters = null,
        IDocumentRepository? documents = null, IGameDataClient? api = null)
    {
        Display = display ?? new ConsoleDisplay();
        Characters = characters ?? new JsonCharacterRepository();
        Documents = documents ?? new InMemoryDocumentRepository();
        Presenter = new ConsolePresenter(Display);
        Api = api ?? new GenshinApiClient();
    }
}
