using Spectre.Console;
using System.Globalization;
using TravelEase.Application.Enums;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public static class Forms
{
    public static DateOnly? Date(string label, bool optional = false)
    {
        while (true)
        {
            string input = Read(label + " (dd.MM.yyyy)").Trim();
            if (optional && input == "") return null;
            if (DateOnly.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateOnly date)) return date;
            Error("Use dd.MM.yyyy.");
        }
    }

    public static decimal? Price(string label, bool optional = false)
    {
        while (true)
        {
            string input = Read(label + " (AZN)").Trim().Replace(',', '.');
            if (optional && input == "") return null;
            if (decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out decimal price) && price < 10000000000000000m && decimal.Round(price, 2) == price
                && (optional || price > 0)) return price;
            Error("Enter a valid price with up to two decimal places.");
        }
    }

    public static SortDirection Direction(string field)
    {
        string order = Choose("Sort by " + field, "1. ASC", "2. DESC");
        return order == "1. ASC" ? SortDirection.Asc : SortDirection.Desc;
    }

    public static void Pages<T>(IReadOnlyList<T> items, string[] columns, Func<T, string[]> row)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("No results.");
            return;
        }

        int page = 0;
        int pageCount = (items.Count + 7) / 8;
        while (true)
        {
            var table = new Table().RoundedBorder();
            foreach (string column in columns)
                table.AddColumn("[aqua]" + column + "[/]");
            foreach (T item in items.Skip(page * 8).Take(8))
                table.AddRow(row(item));
            AnsiConsole.Write(table);
            Console.WriteLine($"{items.Count} results · Page {page + 1}/{pageCount}");
            if (pageCount == 1) return;
            var actions = new List<string>();
            if (page < pageCount - 1) actions.Add("Next");
            if (page > 0) actions.Add("Previous");
            actions.Add("Back");
            string choice = Choose("Pages", actions.ToArray());
            if (choice == "Back") return;
            page += choice == "Next" ? 1 : -1;
        }
    }
}
