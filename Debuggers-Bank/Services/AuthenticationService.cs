using System.Collections.Generic;
using Debuggers_Bank.Entities;

namespace Debuggers_Bank.Services
{
    internal class AuthenticationService
    {
        private List<User> users;

        public AuthenticationService(List<User> userList)
        {
            users = userList;
        }

        public List<User> GetOtherUsers(User currentUser)
        {
            return users.FindAll(user => user != currentUser);
        }

        public User? FindUser(string username)
        {
            foreach (User user in users)
            {
                if (user.Username == username)
                {
                    return user;
                }
                
            }
            return null;
        }


        public bool Login(string username, string password)
        {
            User? user = FindUser(username);
            if (user == null)
            {
                Console.WriteLine("Username not found!");
                return false;
            }
            

            if (user.IsLocked == true) 
            {
                Console.WriteLine("Your account is locked. Please restart the program.");
                return false;
            }
            
            if (user.Password == password)
            {
                user.FailedLoginAttempts = 0;
                return true;
            }
            else
            {
                Console.WriteLine("Incorrect password!");
                user.FailedLoginAttempts++;
                if (user.FailedLoginAttempts >= 3)
                {
                    Console.WriteLine("Your account is now locked!");
                    user.IsLocked = true;
                    
                }
                else
                {
                    int remainingAttempts = 3 - user.FailedLoginAttempts;
                    Console.WriteLine($"You have {remainingAttempts} attempts remaining.");
                }
                
            }
            return false;
        }
    }
}
