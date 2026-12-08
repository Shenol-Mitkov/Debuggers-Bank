using Debuggers_Bank.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Services
{
    internal class AdminService
    {
        private List<User> users;

        public AdminService(List<User> userList)
        {
            users = userList;
        }

        public bool UsernameExists(string username)
        {
            foreach(User user in users)
            {
                if(user.Username == username)
                {
                    return true;
                }
                
            }
            return false;
        }

        public void CreateDefaultUsers()
        {
            CreateUserInternal("Shenol", "shenol123");
            CreateUserInternal("Omar", "omar123");
            CreateUserInternal("Farid", "farid 123");

            User admin = new User("Admin", "admin123");
            admin.Role = UserRole.Admin;
            users.Add(admin);
            
        }

        public void CreateUser(User currentUser, string username, string password)
        {
            if (currentUser.Role != UserRole.Admin)
            {
                Console.WriteLine("Access denied! Only administrators can create users.");
                return;
            }
            CreateUserInternal(username, password);
        }

        private void CreateUserInternal(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                Console.WriteLine("Username cannot be empty!");
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Password cannot be empty!");
                return;
            }

            if(UsernameExists(username))
            {
                Console.WriteLine("Username already exists!");
                return;
            }
            User user = new User(username, password);
            Accounts.CreateDefaultAccounts(user);
            users.Add(user);

            Console.WriteLine("User created successfully!");
        }
    }
}
