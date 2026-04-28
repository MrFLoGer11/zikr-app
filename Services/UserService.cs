using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Zikr2.Services;
using Zikr2.Models;

namespace Zikr2.Services
{
    public static class UserService
    {
        private static List<User> _users = new List<User>();
        private static int _nextId = 1;
        private static bool _isLoaded = false;

        private static async Task EnsureLoaded()
        {
            if (!_isLoaded)
            {
                _users = await DatabaseService.LoadUsersAsync();
                if (_users.Count == 0)
                {
                    CreateTestUsers();
                }
                else
                {
                    _nextId = _users.Max(u => u.Id) + 1;
                }
                _isLoaded = true;
            }
        }

        private static void CreateTestUsers()
        {
            _users = new List<User>();
            _nextId = 1;

            _users.Add(new User
            {
                Id = _nextId++,
                Login = "admin",
                Password = "admin",
                FullName = "Администратор",
                Role = UserRole.Администратор,
                Phone = "+7 (999) 123-45-67",
                Email = "admin@efko.ru",
                IsActive = true,
                CreatedDate = DateTime.Now.AddDays(-30)
            });

            _users.Add(new User
            {
                Id = _nextId++,
                Login = "master",
                Password = "12345",
                FullName = "Мастер Сидоров",
                Role = UserRole.Мастер,
                Phone = "+7 (999) 234-56-78",
                Email = "master@efko.ru",
                IsActive = true,
                CreatedDate = DateTime.Now.AddDays(-20)
            });

            _users.Add(new User
            {
                Id = _nextId++,
                Login = "petrov",
                Password = "1111",
                FullName = "Слесарь Петров",
                Role = UserRole.Слесарь,
                Phone = "+7 (999) 345-67-89",
                Email = "petrov@efko.ru",
                IsActive = true,
                CreatedDate = DateTime.Now.AddDays(-10)
            });
        }

        public static async Task<List<User>> GetAllUsers()
        {
            await EnsureLoaded();
            return _users.OrderBy(u => u.FullName).ToList();
        }

        public static async Task<User?> GetUserByLogin(string login)
        {
            await EnsureLoaded();
            return _users.FirstOrDefault(u => u.Login == login);
        }

        public static async Task<User?> GetUserById(int id)
        {
            await EnsureLoaded();
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public static async Task<bool> ValidateUser(string login, string password)
        {
            await EnsureLoaded();
            return _users.Any(u => u.Login == login && u.Password == password && u.IsActive);
        }

        public static async Task<UserRole?> GetUserRole(string login)
        {
            await EnsureLoaded();
            return _users.FirstOrDefault(u => u.Login == login)?.Role;
        }

        public static async Task AddUser(User user)
        {
            await EnsureLoaded();
            user.Id = _nextId++;
            user.CreatedDate = DateTime.Now;
            _users.Add(user);
            await DatabaseService.SaveUsersAsync(_users);
        }

        public static async Task UpdateUser(User updatedUser)
        {
            await EnsureLoaded();
            var user = _users.FirstOrDefault(u => u.Id == updatedUser.Id);
            if (user != null)
            {
                user.FullName = updatedUser.FullName;
                user.Phone = updatedUser.Phone;
                user.Email = updatedUser.Email;
                user.Role = updatedUser.Role;
                user.IsActive = updatedUser.IsActive;
                if (!string.IsNullOrEmpty(updatedUser.Password))
                    user.Password = updatedUser.Password;
                await DatabaseService.SaveUsersAsync(_users);
            }
        }

        public static async Task<List<User>> GetUsersByRole(UserRole role)
        {
            await EnsureLoaded();
            return _users.Where(u => u.Role == role && u.IsActive).ToList();
        }
    }
}