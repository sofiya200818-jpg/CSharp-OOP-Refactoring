using Cli.App.FileManager;
using Xunit;

namespace Tests;

public class FileManagerTests
{
    [Fact]
    public void EditMode_SavesChangesWithoutRestartingApplication()
    {
        string directory = Path.Combine(Path.GetTempPath(), "FileManagerTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "note.txt");
        File.WriteAllText(file, "old text");
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        try
        {
            Console.SetIn(new StringReader("open note.txt\nedit\nnew text\n:save\nclose\nexit\n"));
            Console.SetOut(new StringWriter());
            new FileManagerApplication(directory).Run();
            Assert.Equal("old text" + Environment.NewLine + "new text", File.ReadAllText(file));
        }
        finally
        {
            Console.SetIn(originalInput); Console.SetOut(originalOutput);
            Directory.Delete(directory, recursive: true);
        }
    }

    [Fact]
    public void CancelEdit_DoesNotChangeOriginalFile()
    {
        string directory = Path.Combine(Path.GetTempPath(), "FileManagerTests_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        string file = Path.Combine(directory, "note.txt");
        File.WriteAllText(file, "original");
        TextReader originalInput = Console.In;
        TextWriter originalOutput = Console.Out;
        try
        {
            Console.SetIn(new StringReader("open note.txt\nedit\nchanged\n:cancel\nclose\nexit\n"));
            Console.SetOut(new StringWriter());
            new FileManagerApplication(directory).Run();
            Assert.Equal("original", File.ReadAllText(file));
        }
        finally
        {
            Console.SetIn(originalInput); Console.SetOut(originalOutput);
            Directory.Delete(directory, recursive: true);
        }
    }
}
