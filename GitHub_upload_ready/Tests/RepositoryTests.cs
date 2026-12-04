using Game.Core.Characters;
using Infra.Data;
using Xunit;
namespace Tests;
public class RepositoryTests
{
    [Fact]
    public void CharacterRepository_AddAndFindCharacter()
    {
        var repository = new InMemoryCharacterRepository();
        var rabbit = new Rabbit("Bunny");
        repository.Add(rabbit);
        Assert.True(repository.TryGet("bUnNy", out var found));
        Assert.Same(rabbit, found);
    }

    [Fact]
    public void CharacterRepository_GetAllReturnsCharacters()
    {
        var repository = new InMemoryCharacterRepository();
        repository.Add(new Rabbit("Rabbit"));
        repository.Add(new Wolf("Wolf"));
        Assert.Equal(2, repository.GetAll().Count);
    }

    [Fact]
    public void JsonCharacterRepository_PersistsSupportedCharacters()
    {
        string file = Path.Combine(Path.GetTempPath(), $"characters-{Guid.NewGuid():N}.json");
        try
        {
            var first = new JsonCharacterRepository(file);
            first.Add(new Rabbit("PersistentBunny"));
            var second = new JsonCharacterRepository(file);
            Assert.True(second.TryGet("PersistentBunny", out var loaded));
            Assert.IsType<Rabbit>(loaded);
        }
        finally
        {
            if (File.Exists(file)) File.Delete(file);
        }
    }

    [Fact]
    public void DocumentRepository_ReturnsDocumentInstance()
    {
        var repository = new InMemoryDocumentRepository();
        Assert.NotNull(repository.GetDocument());
        Assert.Same(repository.GetDocument(), repository.GetDocument());
    }
}
