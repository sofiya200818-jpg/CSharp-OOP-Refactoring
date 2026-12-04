using System.Linq;
using Cli.App;
using Text.Core;

namespace Cli.App.Commands;

public class TextCommand : ICommand
{
    private readonly StructuredText _document;
    private DocumentContainer _current;
    public string Name => "text";
    public string Description => "Команди роботи з текстовим документом";
    public TextCommand(CommandContext context)
    { _document = context.Documents.GetDocument(); _current = _document; }
    public void Execute(string[] args, CommandContext context)
    {
        if (args.Length == 0) { context.Display.WriteLine("Введіть команду. Для допомоги введіть help."); return; }
        switch (args[0].ToLowerInvariant())
        {
            case "pwd": context.Display.WriteLine(_document.GetPathFor(_current)); break;
            case "ls": ListItems(context); break;
            case "print": context.Presenter.ShowDocument(_document); break;
            case "cd": ChangeDirectory(args.Skip(1).ToArray(), context); break;
            case "up": Up(context); break;
            case "rm": Remove(args.Skip(1).FirstOrDefault(), context); break;
            case "add": Add(args.Skip(1).ToArray(), context); break;
            case "help": context.Display.WriteLine("Команди: pwd, ls, print, cd <name>, cd /, up, rm <name|id>, add container <name>, add leaf <name> <text>, help, exit"); break;
            default: context.Display.WriteLine("Невідома команда. Введіть help."); break;
        }
    }
    private void ListItems(CommandContext context)
    {
        if (!_current.Children.Any()) { context.Display.WriteLine("Контейнер порожній."); return; }
        foreach (var item in _current.Children) context.Display.WriteLine($"{(item is DocumentContainer ? "[Контейнер]" : "[Елемент]" )} {item.Name} (ID: {item.Id})");
    }
    private void Add(string[] args, CommandContext context)
    {
        if (args.Length < 2) { context.Display.WriteLine("Використання: add container <name> або add leaf <name> <text>"); return; }
        try
        {
            if (args[0].Equals("container", StringComparison.OrdinalIgnoreCase)) _current.Add(new DocumentContainer(args[1]));
            else if (args[0].Equals("leaf", StringComparison.OrdinalIgnoreCase))
            { if (args.Length < 3) { context.Display.WriteLine("Вкажіть текст елемента."); return; } _current.Add(new DocumentLeaf(args[1], string.Join(" ", args.Skip(2)))); }
            else { context.Display.WriteLine("Тип має бути container або leaf."); return; }
            context.Display.WriteLine("Елемент додано.");
        } catch (Exception ex) { context.Display.WriteLine("Помилка: " + ex.Message); }
    }
    private void ChangeDirectory(string[] args, CommandContext context)
    {
        if (args.Length == 0) { context.Display.WriteLine("Використання: cd <name> або cd /"); return; }
        if (args[0] == "/") { _current = _document; return; } if (args[0] == "..") { Up(context); return; }
        if (_current.Find(args[0]) is DocumentContainer c) _current = c; else context.Display.WriteLine($"Контейнер '{args[0]}' не знайдено.");
    }
    private void Up(CommandContext context)
    { if (_current.Parent is DocumentContainer p) _current = p; else context.Display.WriteLine("Ви вже в кореневому документі."); }
    private void Remove(string? name, CommandContext context)
    { if (string.IsNullOrWhiteSpace(name)) { context.Display.WriteLine("Використання: rm <name або id>"); return; } var node = _current.Find(name); if (node is null) { context.Display.WriteLine($"Елемент '{name}' не знайдено."); return; } _current.Remove(node); context.Display.WriteLine("Елемент видалено."); }
}
