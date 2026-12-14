using Instagram;
using Instagram.Menus;
using Microsoft.EntityFrameworkCore;

// Ensure database is migrated to latest on startup
try
{
    using var db = new Baza();
    db.Database.Migrate();
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to apply database migrations on startup: {ex.Message}");
}

while (true)
{
    try
    {
        Console.WriteLine("Main Menu:");
        Console.WriteLine("1. User Menu");
        Console.WriteLine("2. Post Menu");
        Console.WriteLine("x. Exit");
        Console.Write("Select an option: ");
        string choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                UserMenu.Show();
                break;
            case "2":
                PostMenu.Show();
                break;
            case "x":
                return;
            default:
                Console.WriteLine("Invalid option. Please try again.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}



