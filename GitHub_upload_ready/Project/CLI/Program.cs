using Cli.App;
using Cli.App.Commands;
using Infra.Display;
using Cli.App.FileManager;

IDisplay display = new ConsoleDisplay();
CommandContext context = new(display);
Console.WriteLine("Оберіть режим: text, chars або files (можна передати аргументом запуску).");
string mode = args.Length > 0 ? args[0].ToLowerInvariant() : ReadMode(display);
CommandRegistry registry = new();
registry.Register(new TextCommand(context));
registry.Register(new CharactersCommand());
registry.Register(new FileManagerCommand());
if (!registry.TryGet(mode, out ICommand? active) || active is null) { display.WriteLine("Невідомий режим. Запустіть програму з аргументом text, chars або files."); return; }
Console.WriteLine($"Режим {mode}. Введіть help для списку команд або exit для виходу.");
while (true)
{
    Console.Write("> "); string? input = Console.ReadLine(); if (input is null) break; if (string.IsNullOrWhiteSpace(input)) continue;
    string[] parsed; try { parsed = CommandParser.Parse(input); } catch (FormatException ex) { display.WriteLine(ex.Message); continue; }
    if (parsed.Length == 0) continue; if (parsed[0].Equals("exit", StringComparison.OrdinalIgnoreCase)) break;
    if (parsed[0].Equals("help", StringComparison.OrdinalIgnoreCase)) { PrintHelp(mode); continue; } active.Execute(parsed, context);
}
static string ReadMode(IDisplay d) { while (true) { string choice = d.ReadLine("Режим (text/chars/files): ").Trim().ToLowerInvariant(); if (choice is "text" or "chars" or "files") return choice; d.WriteLine("Введіть text або chars."); } }
static void PrintHelp(string mode) { if (mode == "text") Console.WriteLine("pwd | ls | print | add container <name> | add leaf <name> <text> | cd <name>|/|.. | up | rm <name|id> | help | exit"); else if (mode == "chars") Console.WriteLine("create | ls | add <name> | act <attack|heal|ability> <actor> <target> | api-characters | api-weapons | create-api <id> | equip-api <weapon-id> | status | play <ім’я1> <ім’я2> | game start <ім’я1> <ім’я2> | game load [файл] | help | exit");
else Console.WriteLine("ls | pwd | cd <шлях> | open <файл> | show | edit | close | help | exit"); }
