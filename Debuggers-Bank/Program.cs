using Debuggers_Bank.Entities;
using Debuggers_Bank.Models;
using Debuggers_Bank.Services;
using System.Collections.Generic;

namespace Debuggers_Bank
{
    internal class Program
    {
        static void Main()
        {
         
            List<User> users = new List<User>();
            AdminService adminService = new AdminService(users);
            AuthenticationService authenticationService = new AuthenticationService(users);
            LoanService loanService = new LoanService();

            adminService.CreateDefaultUsers();

            Menu debuggersBank = new Menu(adminService, authenticationService, loanService);
            debuggersBank.ShowMenu();

        }
    }
}
