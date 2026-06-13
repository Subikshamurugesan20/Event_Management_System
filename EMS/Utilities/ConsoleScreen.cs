using Spectre.Console;
using EMS.Shared.Validators;
using EMS.Shared.Common;
using System;
using System.Collections.Generic;

namespace EMS.Utilities;

public static class ConsoleScreen
{
    public static void Header(string title)
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new FigletText("CEMS").Centered().Color(Color.MediumPurple));
        var rule = new Rule($"[deeppink1]{Markup.Escape(title)}[/]");
        rule.Style = "cyan";
        rule.Justification = Justify.Left;
        AnsiConsole.Write(rule);
        AnsiConsole.WriteLine();
    }

    public static string Menu(string title, string[] options)
    {
        var panelContent = new System.Text.StringBuilder();
        for (int i = 0; i < options.Length; i++)
        {
            panelContent.AppendLine($"  [bold yellow]>[/] {Markup.Escape(options[i])}");
        }

        var panel = new Panel(panelContent.ToString().TrimEnd())
        {
            Header = new PanelHeader($"[bold cyan] {Markup.Escape(title)} [/]"),
            Border = BoxBorder.Rounded,
            Padding = new Padding(2, 1, 2, 1)
        };
        panel.BorderColor(Color.MediumPurple);

        AnsiConsole.Write(panel);

        AnsiConsole.Markup("[bold magenta]Select Option > [/]");
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    public static string ReadRequired(string label, string example)
    {
        while (true)
        {
            AnsiConsole.Markup($"[cyan]{Markup.Escape(label)}[/] [grey](Example: {Markup.Escape(example)})[/] : ");
            string value = (Console.ReadLine() ?? string.Empty).Trim();
            if (value == "0") throw new GoBackException();
            string error;
            if (InputValidator.Required(value, out error)) return value;
            Error(error);
        }
    }

    public static string ReadEmail(string label)
    {
        while (true)
        {
            string value = ReadRequired(label, "xyz123@gmail.com");
            string error;
            if (InputValidator.Email(value, out error)) return value;
            Error(error);
        }
    }

    public static string ReadMobile(string label)
    {
        while (true)
        {
            string value = ReadRequired(label, "+91-9876543210");
            string error;
            if (InputValidator.Mobile(value, out error)) return value;
            Error(error);
        }
    }

    public static int ReadInt(string label)
    {
        while (true)
        {
            string value = ReadRequired(label, "1500");
            string error;
            if (InputValidator.PositiveInt(value, out error)) return int.Parse(value);
            Error(error);
        }
    }

    public static decimal ReadAmount(string label)
    {
        while (true)
        {
            string value = ReadRequired(label, "15000");
            string error;
            if (InputValidator.PositiveDecimal(value, out error)) return decimal.Parse(value);
            Error(error);
        }
    }

    public static DateTime ReadDate(string label)
    {
        while (true)
        {
            string value = ReadRequired(label, "25/08/2026");
            string error;
            if (InputValidator.FutureDate(value, out error))
            {
                string[] formats = { "dd-MM-yyyy", "dd/MM/yyyy" };
                if (DateTime.TryParseExact(value, formats, null, System.Globalization.DateTimeStyles.None, out var date))
                {
                    return date;
                }
            }
            Error(error);
        }
    }

    public static string ReadPassword(string label)
    {
        bool visible = false;
        List<char> chars = new List<char>();
        AnsiConsole.MarkupLine("[grey]Press F2 to Show/Hide Password[/]");
        int top = Console.CursorTop;
        while (true)
        {
            RenderPassword(label, visible, chars, top);
            ConsoleKeyInfo key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.Enter:
                    RenderPassword(label, visible, chars, top);
                    Console.WriteLine();
                    string value = new string(chars.ToArray());
                    if (value == "0") throw new GoBackException();
                    if (!string.IsNullOrWhiteSpace(value)) return value;
                    Error("Password is required.");
                    chars.Clear();
                    AnsiConsole.MarkupLine("[grey]Press F2 to Show/Hide Password[/]");
                    top = Console.CursorTop;
                    break;
                case ConsoleKey.Backspace:
                    if (chars.Count > 0) chars.RemoveAt(chars.Count - 1);
                    break;
                case ConsoleKey.F2:
                    visible = !visible;
                    break;
                default:
                    if (!char.IsControl(key.KeyChar)) chars.Add(key.KeyChar);
                    break;
            }
        }
    }

    private static void RenderPassword(string label, bool visible, List<char> chars, int top)
    {
        string prefix = label + (visible ? " (Visible): " : " (Hidden): ");
        string value = visible ? new string(chars.ToArray()) : new string('*', chars.Count);
        Console.SetCursorPosition(0, top);
        Console.Write(new string(' ', Math.Max(0, Console.WindowWidth - 1)));
        Console.SetCursorPosition(0, top);
        Console.Write(prefix + value);
    }

    public static bool Confirm(string message)
    {
        AnsiConsole.Markup($"[bold yellow]{Markup.Escape(message)} [[Y/N]]: [/]");
        string input = (Console.ReadLine() ?? string.Empty).Trim();
        if (input == "0") throw new GoBackException();
        return input.Equals("Y", StringComparison.OrdinalIgnoreCase);
    }

    public static void Success(string message) => 
        AnsiConsole.Write(new Panel("[bold green] SUCCESS[/]\n" + Markup.Escape(message))
            .Border(BoxBorder.Rounded).BorderColor(Color.Green));

    public static void Error(string message) => 
        AnsiConsole.Write(new Panel("[bold red] ERROR[/]\n" + Markup.Escape(message))
            .Border(BoxBorder.Rounded).BorderColor(Color.Red));

    public static void Warning(string message) => 
        AnsiConsole.Write(new Panel("[bold yellow] WARNING[/]\n" + Markup.Escape(message))
            .Border(BoxBorder.Rounded).BorderColor(Color.Yellow));

    public static void Pause() 
    { 
        AnsiConsole.MarkupLine("[grey]Press Any Key To Continue...[/]"); 
        Console.ReadKey(true); 
    }

    public static void Table(string title, string[] headers, List<string[]> rows)
    {
        AnsiConsole.Write(new Rule($"[bold cyan]{Markup.Escape(title)}[/]").RuleStyle("mediumpurple"));
        var table = new Spectre.Console.Table().Border(TableBorder.Rounded).Expand();
        for (int i = 0; i < headers.Length; i++) 
            table.AddColumn($"[bold magenta]{Markup.Escape(headers[i])}[/]");
        for (int i = 0; i < rows.Count; i++)
        {
            string[] escaped = new string[headers.Length];
            for (int j = 0; j < headers.Length; j++) 
                escaped[j] = j < rows[i].Length ? Markup.Escape(rows[i][j]) : string.Empty;
            table.AddRow(escaped);
        }
        AnsiConsole.Write(table);
    }

    /// <summary>
    /// Displays a paginated table. Press N = Next, P = Previous, Q = Quit.
    /// </summary>
    public static void PaginatedTable(string title, string[] headers, List<string[]> rows, int pageSize = 5)
    {
        if (rows.Count == 0)
        {
            Warning("No records found.");
            Pause();
            return;
        }

        int totalPages = (int)Math.Ceiling((double)rows.Count / pageSize);
        int page = 1;

        while (true)
        {
            AnsiConsole.Clear();
            AnsiConsole.Write(new FigletText("CEMS").Centered().Color(Color.MediumPurple));
            AnsiConsole.Write(new Rule($"[bold cyan]{Markup.Escape(title)}[/]").RuleStyle("mediumpurple"));

            int start = (page - 1) * pageSize;
            int end   = Math.Min(start + pageSize, rows.Count);

            // Page info banner
            AnsiConsole.Write(new Panel(
                $"[bold yellow]Page {page} of {totalPages}[/]   " +
                $"[bold cyan]Record Count: {rows.Count}[/]   " +
                $"[grey]Showing {start + 1}–{end} of {rows.Count}[/]")
            { Border = BoxBorder.Rounded, Padding = new Padding(1, 0) });
            AnsiConsole.WriteLine();

            // Sub-list for this page
            var pageRows = new List<string[]>();
            for (int i = start; i < end; i++) pageRows.Add(rows[i]);

            var table = new Spectre.Console.Table().Border(TableBorder.Rounded).Expand();
            for (int i = 0; i < headers.Length; i++)
                table.AddColumn($"[bold magenta]{Markup.Escape(headers[i])}[/]");
            foreach (var row in pageRows)
            {
                string[] escaped = new string[headers.Length];
                for (int j = 0; j < headers.Length; j++)
                    escaped[j] = j < row.Length ? Markup.Escape(row[j]) : string.Empty;
                table.AddRow(escaped);
            }
            AnsiConsole.Write(table);
            AnsiConsole.WriteLine();

            // Navigation
            var navOptions = new List<string>();
            if (page > 1)            navOptions.Add("[N] Next");
            if (page < totalPages)   navOptions.Add("[P] Prev");
            navOptions.Add("[Q] Back");

            AnsiConsole.MarkupLine("[grey]Navigation: " + string.Join("  |  ", navOptions) + "[/]");
            AnsiConsole.Markup("[bold magenta]Enter choice > [/]");
            string nav = (Console.ReadLine() ?? string.Empty).Trim().ToUpperInvariant();
            if (nav == "N" && page < totalPages) page++;
            else if (nav == "P" && page > 1)     page--;
            else if (nav == "Q" || nav == "0")   break;
        }
    }
}
