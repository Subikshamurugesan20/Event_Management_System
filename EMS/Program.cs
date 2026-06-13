using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using EMS.Features.Admin.UI;
using EMS.Features.Authentication.DTOs;
using EMS.Features.Authentication.Records;
using EMS.Features.Authentication.Services;
using EMS.Features.Client.UI;
using EMS.Features.Organizer.UI;
using EMS.Infrastructure.Database;
using EMS.Shared.Common;
using EMS.Utilities;
using Spectre.Console;

namespace EMS;

public class Program
{
    private static readonly AuthenticationService Authentication = new AuthenticationService();
    private static readonly SessionContext Session = new SessionContext();

    public static async Task Main()
    {
        DataStore.Seed();
        DatabaseConnection.GetConnection().Open();
        Directory.CreateDirectory(Path.Combine("Assets", "Exports", "ReportExporters"));
        Directory.CreateDirectory(Path.Combine("Assets", "Exports", "Invoices"));
        Directory.CreateDirectory(Path.Combine("Assets", "Exports", "AuditLogs"));
        await MainMenu();
    }

    private static async Task MainMenu()
    {
        bool exit = false;
        while (!exit)
        {
            ConsoleScreen.Header("CORPORATE EVENT MANAGEMENT SYSTEM");
            string choice = ConsoleScreen.Menu("EVENT MANAGEMENT SYSTEM", new[] { "1. Register", "2. Login", "0. Exit" });
            switch (choice)
            {
                case "1": await Register(); break;
                case "2": await Login(); break;
                case "0": exit = ConsoleScreen.Confirm("Are You Sure To Exit?"); break;
                default: ConsoleScreen.Error("Invalid Input"); ConsoleScreen.Pause(); break;
            }
        }
    }

    private static async Task Register()
    {
        try
        {
            ConsoleScreen.Header("CLIENT REGISTRATION");
            string name = ConsoleScreen.ReadRequired("Client Name", "Subiksha");
            string company = ConsoleScreen.ReadRequired("Company Name", "XYZ Pvt Ltd");
            string email = ConsoleScreen.ReadEmail("Email");
            string mobile = ConsoleScreen.ReadMobile("Phone Number");
             
            Console.WriteLine("Currently we support events in Chennai only. We are expanding to other cities soon.");
        
            string city = ConsoleScreen.ReadRequired("City","Chennai-Only");
            string username = ConsoleScreen.ReadRequired("Username", "Subiksha123");
            string password = ConsoleScreen.ReadPassword("Password");
            string confirmPassword = ConsoleScreen.ReadPassword("Confirm Password");
            if (password != confirmPassword)
            {
                ConsoleScreen.Error("Password and Confirm Password do not match.");
                ConsoleScreen.Pause();
                return;
            }
            ConsoleScreen.Table("Registration Preview", new[] { "Name", "Email", "Mobile", "Username", "City" }, new List<string[]> { new[] { name, email, mobile, username, city } });
            if (!ConsoleScreen.Confirm("Do you want to register?"))
            {
                ConsoleScreen.Warning("Registration Cancelled.");
                ConsoleScreen.Pause();
                return;
            }
            Authentication.Register(new RegisterClientDto { Name = name, CompanyName = company, Email = email, Mobile = mobile, City = city, Username = username, Password = password });
            ConsoleScreen.Success("Registration Successful. Please Login To Continue.");
            await Task.Delay(700);
            ConsoleScreen.Pause();
        }
        catch (GoBackException)
        {
            ConsoleScreen.Warning("Registration Cancelled.");
            ConsoleScreen.Pause();
        }
    }

    private static async Task Login()
    {
        try
        {
            ConsoleScreen.Header("LOGIN");
            string username = ConsoleScreen.ReadRequired("Username / Email", "Admin");
            string password = ConsoleScreen.ReadPassword("Password");
            LoginResult result = Authentication.Login(
                 new LoginDto
                 {
                     UsernameOrEmail = username,
                     Password = password
                 });

            
            if (!result.IsSuccess)
            {
                ConsoleScreen.Error("Invalid username or password.");
                ConsoleScreen.Pause();
                return;
            }
            Session.UserId = result.UserId;
            Session.Username = result.Username;
            Session.Role = result.Role;
            Session.ClientId = result.ClientId;
            Session.LoginTime = DateTime.Now;
            ConsoleScreen.Success("Login Successful. Welcome " + result.Username);
            await Task.Delay(700);
            ShowSessionSummary();
            NavigateByRole();
        }
        catch (GoBackException)
        {
            // Return to Main Menu silently
        }
    }

    private static void ShowSessionSummary()
    {
        AnsiConsole.Clear();
        AnsiConsole.Write(new FigletText("CEMS").Centered().Color(Color.MediumPurple));

        var rule = new Rule("[deeppink1]LOGIN SUCCESSFUL[/]");
        rule.Style = "green";
        rule.Justification = Justify.Center;
        AnsiConsole.Write(rule);
        AnsiConsole.WriteLine();

        string loginDate = Session.LoginTime.ToString("dd-MM-yyyy");
        string loginTime = Session.LoginTime.ToString("hh:mm tt");

        string body =
            $"[bold cyan]Role              :[/] {Markup.Escape(Session.Role)}\n" +
            $"[bold cyan]User              :[/] {Markup.Escape(Session.Username)}\n" +
            $"[bold cyan]User ID           :[/] {Session.UserId}" +
            (Session.Role == "Client" ? $"\n[bold cyan]Client ID         :[/] {Session.ClientId}" : "") +
            $"\n[bold cyan]Login Date        :[/] {loginDate}" +
            $"\n[bold cyan]Login Time        :[/] {loginTime}" +
            $"\n\n[bold green]Status            :[/] [green]Active Session[/]";

        AnsiConsole.Write(new Panel(body)
        {
            Header    = new PanelHeader("[bold yellow] USER SESSION SUMMARY [/]"),
            Border    = BoxBorder.Double,
            Padding   = new Padding(3, 1)
        });
        AnsiConsole.WriteLine();

        var pressKey = new Rule("[grey]Press Any Key To Continue...[/]");
        pressKey.Style = "grey";
        AnsiConsole.Write(pressKey);
        Console.ReadKey(true);
    }

    private static void NavigateByRole()
    {
        switch (Session.Role)
        {
            case "Admin":
                new AdminDashboard(Session.Username).Show();
                break;
            case "Organizer":
                new OrganizerDashboard(Session.Username).Show();
                break;
            case "Client":
                new ClientDashboard(Session.ClientId, Session.Username).Show();
                break;
            default:
                ConsoleScreen.Error("Role not found.");
                ConsoleScreen.Pause();
                break;
        }
        Session.Clear();
        ConsoleScreen.Success("Logged Out Successfully. Returning To Login Page...");
        Thread.Sleep(700);
    }
}