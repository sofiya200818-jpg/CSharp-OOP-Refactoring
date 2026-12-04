namespace Cli.App;

public static class CommandParser
{
    public static string[] Parse(string input)
    {
        List<string> result = new();
        System.Text.StringBuilder current = new();
        bool quoted = false;

        foreach (char ch in input)
        {
            if (ch == '"')
            {
                quoted = !quoted;
            }
            else if (char.IsWhiteSpace(ch) && !quoted)
            {
                if (current.Length > 0)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
            }
            else
            {
                current.Append(ch);
            }
        }

        if (quoted)
            throw new FormatException("Не закрита подвійна лапка.");

        if (current.Length > 0)
            result.Add(current.ToString());

        return result.ToArray();
    }
}