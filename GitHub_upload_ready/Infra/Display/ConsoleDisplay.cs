namespace Infra.Display;

/// <summary>Консольна реалізація відображення.</summary>
public sealed class ConsoleDisplay : IDisplay
{
    public void Write(string message) => Console.Write(message);
    public void WriteLine(string message = "") => Console.WriteLine(message);
    public string ReadLine(string prompt = "")
    {
        if (!string.IsNullOrEmpty(prompt)) Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }
}
