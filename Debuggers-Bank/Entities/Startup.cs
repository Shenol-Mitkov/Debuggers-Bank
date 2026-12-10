using Debuggers_Bank.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Entities
{
    internal class Startup
    {
        public void Start()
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
