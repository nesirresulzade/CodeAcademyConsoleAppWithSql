using Spectre.Console;

namespace TravelEase.Presentation;

public static class Screen
{
    public static void Header(string title)
    {
        if (!Console.IsOutputRedirected)
            Console.Clear();
        AnsiConsole.Write(new Panel(new Markup("[bold aqua]TravelEase[/]  [grey]/[/]  " + Markup.Escape(title)))
            .Border(BoxBorder.Rounded).BorderColor(Color.Blue).Expand());
    }

    public static string Choose(string title, params string[] options)
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.WriteLine(title);
            for (int i = 0; i < options.Length; i++)
                Console.WriteLine($"{i + 1}. {options[i]}");
            return options[Number("Choice", options.Length) - 1];
        }

        return AnsiConsole.Prompt(new SelectionPrompt<string>()
            .Title(Markup.Escape(title))
            .PageSize(12)
            .HighlightStyle(new Style(Color.Orange1))
            .UseConverter(Markup.Escape)
            .AddChoices(options));
    }

    public static string Read(string label)
    {
        AnsiConsole.Markup($"[aqua]{Markup.Escape(label)}[/]  ");
        string? text = Console.ReadLine();
        if (text == null) throw new EndOfStreamException();
        if (text.Trim() == "/back") throw new OperationCanceledException();
        return text;
    }

    public static int Number(string label, int maximum = int.MaxValue)
    {
        while (true)
        {
            if (int.TryParse(Read(label), out int value) && value > 0 && value <= maximum)
                return value;
            Error("Enter a valid positive number.");
        }
    }

    public static bool Confirm(string message)
    {
        return Choose(message, "No", "Yes") == "Yes";
    }

    public static void Success(string message)
    {
        AnsiConsole.MarkupLine($"[green]{Markup.Escape(message)}[/]");
    }

    public static void Error(string message)
    {
        AnsiConsole.MarkupLine($"[red]{Markup.Escape(message)}[/]");
    }

    public static void Pause()
    {
        if (!Console.IsInputRedirected) Read("Press Enter to continue");
    }

    public static void Run(Action action)
    {
        try
        {
            action();
        }
        catch (OperationCanceledException) { return; }
        catch (EndOfStreamException) { throw; }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException or UnauthorizedAccessException)
        {
            Error(ex.Message);
        }
        catch (Exception ex) when (ex is System.Data.Common.DbException or Microsoft.EntityFrameworkCore.DbUpdateException)
        {
            Error("Database operation failed. Check SQL Server and the migration.");
        }
        Pause();
    }
}
