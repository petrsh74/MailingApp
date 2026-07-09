using Dapper;
using Microsoft.Data.SqlClient;

namespace MailingApp;

internal static class Program
{
    private const string ConnectionString =
        @"Server=DESKTOP-VNHQ7TP\SQLEXPRESS;Database=MailingListDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=True;";

    private static SqlConnection? connection;

    private static async Task Main()
    {
        bool running = true;
        while (running)
        {
            PrintMenu();
            string? choice = Console.ReadLine();
            try
            {
                switch (choice)
                {
                    case "1":
                        Connect();
                        break;
                    case "2":
                        Disconnect();
                        break;
                    case "3":
                        await ShowAllBuyers();
                        break;
                    case "4":
                        await ShowAllEmails();
                        break;
                    case "5":
                        await ShowAllCategories();
                        break;
                    case "6":
                        await ShowAllPromotions();
                        break;
                    case "7":
                        await ShowAllCities();
                        break;
                    case "8":
                        await ShowAllCountries();
                        break;
                    case "9":
                        await ShowBuyersByCity();
                        break;
                    case "10":
                        await ShowBuyersByCountry();
                        break;
                    case "11":
                        await ShowPromotionsByCountry();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            Console.WriteLine();
        }

        Disconnect();
    }

    private static void PrintMenu()
    {
        Console.WriteLine("=== Список розсилки товарів ===");
        Console.WriteLine("1. Підключитися до бази даних");
        Console.WriteLine("2. Відключитися від бази даних");
        Console.WriteLine("3. Показати всіх покупців");
        Console.WriteLine("4. Показати email усіх покупців");
        Console.WriteLine("5. Показати список розділів");
        Console.WriteLine("6. Показати список акційних товарів");
        Console.WriteLine("7. Показати список міст");
        Console.WriteLine("8. Показати список країн");
        Console.WriteLine("9. Показати покупців з конкретного міста");
        Console.WriteLine("10. Показати покупців з конкретної країни");
        Console.WriteLine("11. Показати акції для конкретної країни");
        Console.WriteLine("0. Вихід");
        Console.Write("Ваш вибір: ");
    }

    private static void Connect()
    {
        try
        {
            connection = new SqlConnection(ConnectionString);
            connection.Open();
            Console.WriteLine("Підключення до бази даних успішне.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не вдалося підключитися до бази даних: {ex.Message}");
            connection = null;
        }
    }

    private static void Disconnect()
    {
        if (connection != null)
        {
            connection.Close();
            connection.Dispose();
            connection = null;
            Console.WriteLine("Відключення від бази даних виконано.");
        }
        else
        {
            Console.WriteLine("З'єднання з базою даних не встановлено.");
        }
    }

    private static bool EnsureConnected()
    {
        if (connection == null || connection.State != System.Data.ConnectionState.Open)
        {
            Console.WriteLine("Спочатку підключіться до бази даних (пункт 1).");
            return false;
        }
        return true;
    }

    private static async Task ShowAllBuyers()
    {
        if (!EnsureConnected()) return;

        const string sql = @"
            SELECT b.FullName, b.BirthDate, b.Gender, b.Email, c.Name AS City, co.Name AS Country
            FROM Buyers b
            JOIN Cities c ON b.CityId = c.Id
            JOIN Countries co ON b.CountryId = co.Id";

        var buyers = await connection!.QueryAsync(sql);
        foreach (var b in buyers)
        {
            Console.WriteLine($"{b.FullName} | {b.BirthDate:yyyy-MM-dd} | {b.Gender} | {b.Email} | {b.City}, {b.Country}");
        }
    }

    private static async Task ShowAllEmails()
    {
        if (!EnsureConnected()) return;

        var emails = await connection!.QueryAsync<string>("SELECT Email FROM Buyers");
        foreach (var email in emails)
        {
            Console.WriteLine(email);
        }
    }

    private static async Task ShowAllCategories()
    {
        if (!EnsureConnected()) return;

        var categories = await connection!.QueryAsync<Category>("SELECT * FROM Categories");
        foreach (var c in categories)
        {
            Console.WriteLine($"{c.Id}. {c.Name}");
        }
    }

    private static async Task ShowAllPromotions()
    {
        if (!EnsureConnected()) return;

        const string sql = @"
            SELECT p.ProductName, cat.Name AS Category, co.Name AS Country, p.StartDate, p.EndDate
            FROM Promotions p
            JOIN Categories cat ON p.CategoryId = cat.Id
            JOIN Countries co ON p.CountryId = co.Id";

        var promotions = await connection!.QueryAsync(sql);
        foreach (var p in promotions)
        {
            Console.WriteLine($"{p.ProductName} | {p.Category} | {p.Country} | {p.StartDate:yyyy-MM-dd} - {p.EndDate:yyyy-MM-dd}");
        }
    }

    private static async Task ShowAllCities()
    {
        if (!EnsureConnected()) return;

        const string sql = @"
            SELECT c.Name AS City, co.Name AS Country
            FROM Cities c
            JOIN Countries co ON c.CountryId = co.Id";

        var cities = await connection!.QueryAsync(sql);
        foreach (var c in cities)
        {
            Console.WriteLine($"{c.City} ({c.Country})");
        }
    }

    private static async Task ShowAllCountries()
    {
        if (!EnsureConnected()) return;

        var countries = await connection!.QueryAsync<Country>("SELECT * FROM Countries");
        foreach (var c in countries)
        {
            Console.WriteLine($"{c.Id}. {c.Name}");
        }
    }

    private static async Task ShowBuyersByCity()
    {
        if (!EnsureConnected()) return;

        Console.Write("Введіть назву міста: ");
        string? city = Console.ReadLine();

        const string sql = @"
            SELECT b.FullName, b.Email, co.Name AS Country
            FROM Buyers b
            JOIN Cities c ON b.CityId = c.Id
            JOIN Countries co ON b.CountryId = co.Id
            WHERE c.Name = @City";

        var buyers = await connection!.QueryAsync(sql, new { City = city });
        foreach (var b in buyers)
        {
            Console.WriteLine($"{b.FullName} | {b.Email} | {b.Country}");
        }
    }

    private static async Task ShowBuyersByCountry()
    {
        if (!EnsureConnected()) return;

        Console.Write("Введіть назву країни: ");
        string? country = Console.ReadLine();

        const string sql = @"
            SELECT b.FullName, b.Email, c.Name AS City
            FROM Buyers b
            JOIN Cities c ON b.CityId = c.Id
            JOIN Countries co ON b.CountryId = co.Id
            WHERE co.Name = @Country";

        var buyers = await connection!.QueryAsync(sql, new { Country = country });
        foreach (var b in buyers)
        {
            Console.WriteLine($"{b.FullName} | {b.Email} | {b.City}");
        }
    }

    private static async Task ShowPromotionsByCountry()
    {
        if (!EnsureConnected()) return;

        Console.Write("Введіть назву країни: ");
        string? country = Console.ReadLine();

        const string sql = @"
            SELECT p.ProductName, cat.Name AS Category, p.StartDate, p.EndDate
            FROM Promotions p
            JOIN Categories cat ON p.CategoryId = cat.Id
            JOIN Countries co ON p.CountryId = co.Id
            WHERE co.Name = @Country";

        var promotions = await connection!.QueryAsync(sql, new { Country = country });
        foreach (var p in promotions)
        {
            Console.WriteLine($"{p.ProductName} | {p.Category} | {p.StartDate:yyyy-MM-dd} - {p.EndDate:yyyy-MM-dd}");
        }
    }
}
