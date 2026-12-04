namespace Cli.App.FileManager;

/// <summary>Команда запуску файлового менеджера в межах поточного процесу CLI.</summary>
public sealed class FileManagerCommand : ICommand
{
    public string Name => "files";
    public string Description => "Перегляд каталогів, відкриття та редагування файлів";
    public void Execute(string[] args, CommandContext context) => new FileManagerApplication().Run();
}
