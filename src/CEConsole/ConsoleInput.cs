namespace CEConsole;

public static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            var line = Console.ReadLine();
            if (int.TryParse(line, out var result))
                return result;
            Console.Write("Введите целое число: ");
        }
    }

    public static string? ReadString(string prompt)
    {
        Console.Write(prompt);
        var line = Console.ReadLine();
        return string.IsNullOrWhiteSpace(line) ? null : line.Trim();
    }

    public static bool Confirm(string prompt = "Подтвердите действие (y/n): ")
    {
        while (true)
        {
            Console.Write(prompt);
            var input = (Console.ReadLine() ?? "").Trim().ToLower();
            if (input is "y" or "yes" or "да" or "д") return true;
            if (input is "n" or "no" or "нет" or "н") return false;
            Console.WriteLine("Введите y/n (или да/нет).");
        }
    }
}