namespace Infra.Display;

/// <summary>Абстракція для відображення інформації користувачу.</summary>
public interface IDisplay
{
    void Write(string message);
    void WriteLine(string message = "");
    string ReadLine(string prompt = "");
}
