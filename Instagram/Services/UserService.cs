using Instagram.Models;
using System;
using System.Linq;

namespace Instagram.Services
{
    internal class UserService
    {
        private Baza baza = new Baza();
        private static User? LoggedInUser { get; set; }

        public void register()
        {
            Console.WriteLine("Enter username:");
            string username = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(username))
                throw new Exception("Username cannot be empty.");

            Console.WriteLine("Enter password:");
            string password = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password cannot be empty.");

            Console.WriteLine("Enter email:");
            string email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email cannot be empty.");
            if (baza.Users.Any(e => e.Email == email))
                throw new Exception("Email already in use.");

            User newUser = new User
            {
                Username = username,
                Password = password,
                Email = email
            };

            baza.Users.Add(newUser);
            baza.SaveChanges();
            Console.WriteLine("Registration successful!");
        }

        public void login()
        {
            Console.WriteLine("Enter email:");
            string email = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(email))
                throw new Exception("Email cannot be empty.");

            Console.WriteLine("Enter password:");
            string password = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(password))
                throw new Exception("Password cannot be empty.");

            var user = baza.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (user == null)
                throw new Exception("Invalid email or password.");

            LoggedInUser = user;
            Console.WriteLine("Login successful!");
            Console.WriteLine($"Logged in user: {user}");
        }

        public void logout()
        {
            if (LoggedInUser == null)
                throw new Exception("No user is currently logged in.");

            LoggedInUser = null;
            Console.WriteLine("Logged out successfully.");
        }

        public void deleteAccount()
        {
            if (LoggedInUser == null)
                throw new Exception("No user is currently logged in.");

            baza.Users.Remove(LoggedInUser);
            baza.SaveChanges();
            LoggedInUser = null;
            Console.WriteLine("Account deleted successfully.");
        }

        public void updateProfile()
        {
            if (LoggedInUser == null)
                throw new Exception("No user is currently logged in.");

            Console.WriteLine("Enter new username (leave blank to keep current):");
            string newUsername = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newUsername))
                LoggedInUser.Username = newUsername;

            Console.WriteLine("Enter new password (leave blank to keep current):");
            string newPassword = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newPassword))
                LoggedInUser.Password = newPassword;

            Console.WriteLine("Enter new email (leave blank to keep current):");
            string newEmail = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newEmail))
            {
                if (baza.Users.Any(u => u.Email == newEmail && u.Id != LoggedInUser.Id))
                    throw new Exception("Email already in use.");
                LoggedInUser.Email = newEmail;
            }

            baza.SaveChanges();
            Console.WriteLine("Profile updated successfully.");
        }

        public void ViewProfile()
        {
            if (LoggedInUser == null)
                throw new Exception("No user is currently logged in.");

            Console.WriteLine(LoggedInUser);
        }

        public User GetLoggedInUser()
        {
            if (LoggedInUser == null)
                throw new Exception("No user is currently logged in.");
            return LoggedInUser;
        }
    }
}