using System;
using System.Collections.Generic;
using System.Linq;

namespace UserManagementApp
{
    // Класс User — содержит только то, что нужно (YAGNI, KISS)
    public class User
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }

        public User(string name, string email, string role)
        {
            Name = name;
            Email = email;
            Role = role;
        }

        public override string ToString()
        {
            return $"Name: {Name}, Email: {Email}, Role: {Role}";
        }
    }

    // Менеджер пользователей — простая реализация без лишних абстракций
    public class UserManager
    {
        private readonly List<User> _users = new List<User>();

        // DRY: общая логика поиска пользователя
        private User FindUserByEmail(string email)
        {
            return _users.FirstOrDefault(u => u.Email == email);
        }

        public void AddUser(string name, string email, string role)
        {
            if (FindUserByEmail(email) == null)
            {
                _users.Add(new User(name, email, role));
                Console.WriteLine($"User {name} added.");
            }
            else
            {
                Console.WriteLine($"User with email {email} already exists.");
            }
        }

        public void RemoveUser(string email)
        {
            var user = FindUserByEmail(email);
            if (user != null)
            {
                _users.Remove(user);
                Console.WriteLine($"User {user.Name} removed.");
            }
            else
            {
                Console.WriteLine($"User with email {email} not found.");
            }
        }

        public void UpdateUser(string email, string newName, string newRole)
        {
            var user = FindUserByEmail(email);
            if (user != null)
            {
                user.Name = newName;
                user.Role = newRole;
                Console.WriteLine($"User {email} updated.");
            }
            else
            {
                Console.WriteLine($"User with email {email} not found.");
            }
        }

        public void ListUsers()
        {
            Console.WriteLine("\nCurrent users:");
            if (_users.Count == 0)
            {
                Console.WriteLine("No users in the system.");
                return;
            }

            foreach (var user in _users)
            {
                Console.WriteLine(user);
            }
        }
    }

    // Точка входа
    internal class Program
    {
        static void Main(string[] args)
        {
            var manager = new UserManager();

            // Демонстрация работы системы
            manager.AddUser("Alice", "alice@example.com", "Admin");
            manager.AddUser("Bob", "bob@example.com", "User");
            manager.ListUsers();

            manager.UpdateUser("bob@example.com", "Bobby", "Moderator");
            manager.ListUsers();

            manager.RemoveUser("alice@example.com");
            manager.ListUsers();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
