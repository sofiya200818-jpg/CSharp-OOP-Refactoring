using System.Text;

namespace Cli.App.FileManager;

/// <summary>Інтерактивний файловий менеджер. Усі режими працюють в одному процесі.</summary>
public sealed class FileManagerApplication
{
    private readonly string _root;
    private string _currentDirectory;
    private string? _openedFile;
    private string? _editingFile;
    private readonly List<string> _editBuffer = new();

    public FileManagerApplication(string? startDirectory = null)
    {
        _root = Path.GetFullPath(startDirectory ?? Environment.CurrentDirectory);
        _currentDirectory = _root;
    }

    public void Run()
    {
        Console.WriteLine("Файловий менеджер. Введіть help для списку команд.");
        while (true)
        {
            Console.Write(_editingFile is not null ? "EDIT> " : _openedFile is not null ? "FILE> " : "DIR> ");
            string? input = Console.ReadLine();
            if (input is null) return;
            if (_editingFile is not null) { HandleEditing(input); continue; }
            if (string.IsNullOrWhiteSpace(input)) continue;
            if (!HandleCommand(input)) return;
        }
    }

    // Повертає false лише для завершення всього застосунку.
    private bool HandleCommand(string input)
    {
        string[] parts = Split(input);
        string command = parts[0].ToLowerInvariant();
        string argument = parts.Length > 1 ? string.Join(" ", parts.Skip(1)) : string.Empty;
        try
        {
            if (_openedFile is not null) return HandleFileMode(command, argument);
            switch (command)
            {
                case "help": ShowHelp(); break;
                case "pwd": Console.WriteLine(_currentDirectory); break;
                case "ls": case "dir": ListDirectory(); break;
                case "cd": ChangeDirectory(argument); break;
                case "open": OpenFile(argument); break;
                case "exit": case "quit": return false;
                default: Console.WriteLine("Невідома команда. Введіть help."); break;
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        { Console.WriteLine($"Помилка: {ex.Message}"); }
        return true;
    }

    private bool HandleFileMode(string command, string argument)
    {
        switch (command)
        {
            case "show": case "print": ShowFile(); break;
            case "edit": BeginEditing(); break;
            case "close": case "back": _openedFile = null; Console.WriteLine("Файл закрито."); break;
            case "help": ShowHelp(); break;
            case "exit": case "quit": _openedFile = null; break;
            default: Console.WriteLine("У режимі файлу доступні: show, edit, close, help, exit."); break;
        }
        return true;
    }

    private void ListDirectory()
    {
        Console.WriteLine($"\nКаталог: {_currentDirectory}");
        foreach (string directory in Directory.GetDirectories(_currentDirectory).OrderBy(x => x))
            Console.WriteLine($"[DIR]  {Path.GetFileName(directory)}");
        foreach (string file in Directory.GetFiles(_currentDirectory).OrderBy(x => x))
            Console.WriteLine($"[FILE] {Path.GetFileName(file)}");
    }

    private void ChangeDirectory(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) { Console.WriteLine("Використання: cd <шлях> або cd .."); return; }
        string target = Path.GetFullPath(Path.IsPathRooted(path) ? path : Path.Combine(_currentDirectory, path));
        EnsureInsideRoot(target);
        if (!Directory.Exists(target)) { Console.WriteLine("Каталог не знайдено."); return; }
        _currentDirectory = target;
    }

    private void OpenFile(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) { Console.WriteLine("Використання: open <ім'я файлу>"); return; }
        string path = Path.GetFullPath(Path.Combine(_currentDirectory, name));
        EnsureInsideRoot(path);
        if (!File.Exists(path)) { Console.WriteLine("Файл не знайдено."); return; }
        _openedFile = path;
        Console.WriteLine($"Відкрито: {Path.GetFileName(path)}");
        ShowFile();
    }

    private void ShowFile()
    {
        if (_openedFile is null) return;
        string content = File.ReadAllText(_openedFile);
        Console.WriteLine(content.Length == 0 ? "[Файл порожній]" : content);
        Console.WriteLine("Команди: edit, close, help.");
    }

    private void BeginEditing()
    {
        if (_openedFile is null) return;
        _editingFile = _openedFile;
        _editBuffer.Clear();
        _editBuffer.AddRange(File.ReadAllLines(_editingFile));
        Console.WriteLine("Режим редагування. Введіть текст з нового рядка.");
        Console.WriteLine(":save — зберегти, :cancel — скасувати, :clear — очистити текст.");
    }

    private void HandleEditing(string line)
    {
        if (line.Equals(":save", StringComparison.OrdinalIgnoreCase))
        {
            File.WriteAllText(_editingFile!, string.Join(Environment.NewLine, _editBuffer), new UTF8Encoding(false));
            Console.WriteLine("Зміни збережено.");
            _editingFile = null;
        }
        else if (line.Equals(":cancel", StringComparison.OrdinalIgnoreCase))
        {
            _editBuffer.Clear(); _editingFile = null; Console.WriteLine("Редагування скасовано.");
        }
        else if (line.Equals(":clear", StringComparison.OrdinalIgnoreCase))
        {
            _editBuffer.Clear(); Console.WriteLine("Текст очищено. Введіть новий вміст.");
        }
        else _editBuffer.Add(line);
    }

    private void EnsureInsideRoot(string path)
    {
        string relative = Path.GetRelativePath(_root, path);
        if (relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal) || Path.IsPathRooted(relative))
            throw new UnauthorizedAccessException("Доступ за межами початкового каталогу заборонено.");
    }

    private static string[] Split(string input)
    {
        // Підтримує аргументи у подвійних лапках, наприклад: open "my file.txt".
        var result = new List<string>(); var current = new StringBuilder(); bool quoted = false;
        foreach (char c in input)
        {
            if (c == '"') { quoted = !quoted; continue; }
            if (char.IsWhiteSpace(c) && !quoted) { if (current.Length > 0) { result.Add(current.ToString()); current.Clear(); } }
            else current.Append(c);
        }
        if (quoted) throw new FormatException("Не закрито подвійні лапки.");
        if (current.Length > 0) result.Add(current.ToString());
        return result.ToArray();
    }

    private static void ShowHelp()
    {
        Console.WriteLine("Команди каталогу: ls/dir, pwd, cd <шлях>, open <файл>, help, exit");
        Console.WriteLine("Команди відкритого файлу: show/print, edit, close/back");
        Console.WriteLine("У режимі редагування: :save, :cancel, :clear. Інші рядки додаються до файлу.");
    }
}
