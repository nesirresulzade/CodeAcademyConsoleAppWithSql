using TravelEase.Application.Constans;
using TravelEase.Application.Validators;
using Spectre.Console;
using System.Globalization;
using TravelEase.Application.Enums;
using static TravelEase.Presentation.Screen;

namespace TravelEase.Presentation;

public static class Forms
{
    public static string TourName(string label)
    {
        while (true)
        {
            string? name = TourValidator.NormalizeName(Read(label));
            if (name != null) return name;
            Error(Messages.InvalidTourName);
        }
    }

    public static DateOnly TourStartDate()
    {
        while (true)
        {
            var date = Date($"Baslama tarixi · en tezi {TourValidator.EarliestStartDate:dd.MM.yyyy}")!.Value;
            if (date >= TourValidator.EarliestStartDate) return date;
            Error(Messages.TourStartDateMustBeFuture);
        }
    }

    public static DateOnly? Date(string label, bool optional = false)
    {
        while (true)
        {
            string input = Read(label + " (dd.MM.yyyy)").Trim();
            if (optional && input == "") return null;
            if (DateOnly.TryParseExact(input, "dd.MM.yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateOnly date)) return date;
            Error(Messages.InvalidDateFormat);
        }
    }

    public static decimal? Price(string label, bool optional = false)
    {
        while (true)
        {
            string input = Read(label + " (AZN)").Trim().Replace(',', '.');
            if (optional && input == "") return null;
            if (!decimal.TryParse(input, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                out decimal price) || decimal.Round(price, 2) != price)
            {
                Error(Messages.InvalidPriceFormat);
                continue;
            }
            if (price > TourValidator.MaxPrice)
            {
                Error(Messages.TourPriceTooLarge);
                continue;
            }
            if (!optional && price <= 0)
            {
                Error(Messages.InvalidTourPrice);
                continue;
            }
            return price;
        }
    }

    public static SortDirection Direction(string field)
    {
        string order = Choose("Sirala: " + field, "1. Artan", "2. Azalan");
        return order == "1. Artan" ? SortDirection.Asc : SortDirection.Desc;
    }

    public static void Pages<T>(IReadOnlyList<T> items, string[] columns, Func<T, string[]> row)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Netice tapilmadi.");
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
            Console.WriteLine($"{items.Count} netice · Sehife {page + 1}/{pageCount}");
            if (pageCount == 1) return;
            var actions = new List<string>();
            if (page < pageCount - 1) actions.Add("Novbeti");
            if (page > 0) actions.Add("Evvelki");
            actions.Add("Geri");
            string choice = Choose("Sehifeler", actions.ToArray());
            if (choice == "Geri") return;
            page += choice == "Novbeti" ? 1 : -1;
        }
    }
}
