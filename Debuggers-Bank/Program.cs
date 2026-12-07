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

            ScheduledTransactionService scheduledTransactionService = new ScheduledTransactionService();

            adminService.CreateDefaultUsers();

            // The bank owner decides that transfers only run every 15 minutes,
            // so the owner is the one who starts the scheduler.
            // The owner is not added to the users list, so nobody can log in as the owner.
            User bankOwner = new User("BankOwner", string.Empty);
            bankOwner.Role = UserRole.Owner;
            scheduledTransactionService.Start(bankOwner);

            Menu debuggersBank = new Menu(adminService, authenticationService, loanService, scheduledTransactionService);
            debuggersBank.ShowMenu();

        }
    }
}
