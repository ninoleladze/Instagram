using Instagram.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Instagram.Menus
{
    internal class UserMenu
    {
       private static UserService userService = new UserService();

        public static void Show()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine("User Menu:");
                    Console.WriteLine("1. Register");
                    Console.WriteLine("2. Login");
                    Console.WriteLine("3. Logout");
                    Console.WriteLine("4. View Profile");
                    Console.WriteLine("x. Exit");
                    Console.Write("Select an option: ");
                    string choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            userService.register();
                            break;
                        case "2":
                            userService.login();
                            break;
                        case "3":
                            userService.logout();
                            Console.WriteLine("Logged out successfully.");
                            break;
                            case "4":
                            userService.ViewProfile();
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
        }
    }
}
