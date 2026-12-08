using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Entities
{
    internal class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public List<Accounts> BankAccounts { get; } = new List<Accounts>();
        public int FailedLoginAttempts { get; set; }
        public bool IsLocked { get; set; }

        // The user's role. New users start as Customer.
        public UserRole Role { get; set; } = UserRole.Customer;

            public User(string username, string password)
            {
            Username = username;
            Password = password;
            FailedLoginAttempts = 0;
            IsLocked = false;
            }

        


    }
}
