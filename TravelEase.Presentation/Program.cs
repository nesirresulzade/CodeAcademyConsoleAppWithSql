using Spectre.Console;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var welcome = new Panel(
    new Markup("[bold aqua]TravelEase[/]\nExplore. Book. Travel."))
    .Border(BoxBorder.Rounded)
    .BorderColor(Color.Blue);

AnsiConsole.Write(welcome);
AnsiConsole.MarkupLine("[grey]Setup preview. No database connected.[/]");
