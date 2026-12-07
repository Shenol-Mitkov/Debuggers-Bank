using Debuggers_Bank.Services;
using System.Globalization;

namespace Debuggers_Bank.Entities
{
    internal class Menu
    {
        private readonly AdminService adminService;
        private readonly AuthenticationService authenticationService;
        private readonly LoanService loanService;
        private readonly ScheduledTransactionService scheduledTransactionService;

        public Menu(
            AdminService adminService,
            AuthenticationService authenticationService,
            LoanService loanService,
            ScheduledTransactionService scheduledTransactionService)
        {
            this.adminService = adminService;
            this.authenticationService = authenticationService;
            this.loanService = loanService;
            this.scheduledTransactionService = scheduledTransactionService;
        }

        // Shows the pre-login options and opens the banking menu after successful authentication.
        public void ShowMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("       Debuggers Bank");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Log in");
                Console.WriteLine("2. Create a user");
                Console.WriteLine("3. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        if (PromptForLogin())
                        {
                            ShowBankMenu();
                            return;
                        }
                        break;
                    case "2":
                        PromptToCreateUser();
                        PauseForUser();
                        break;
                    case "3":
                        Console.WriteLine("Thank you for using Debuggers Bank!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please select 1, 2 or 3.");
                        PauseForUser();
                        break;
                }
            }
        }

        // Routes each logged-in user's selection to the corresponding account or loan operation.
        private void ShowBankMenu()
        {
            while (true)
            {
                // Every time the menu is shown, run the waiting transfers if 15 minutes have passed.
                scheduledTransactionService.ProcessIfDue();

                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("       Debuggers Bank");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Create a new account");
                Console.WriteLine("2. Show all accounts");
                Console.WriteLine("3. Transfer money between accounts (runs every 15 minutes)");
                Console.WriteLine("4. Show transaction history");
                Console.WriteLine("5. Apply for a loan");
                Console.WriteLine("6. Exit");
                Console.WriteLine("==============================");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Clear();
                        Accounts.CreateAccount();
                        PauseForUser();
                        break;
                    case "2":
                        Console.Clear();
                        Accounts.ShowAccounts();
                        PauseForUser();
                        break;
                    case "3":
                        Console.Clear();
                        PromptForScheduledTransfer();
                        PauseForUser();
                        break;
                    case "4":
                        Console.Clear();
                        Accounts.ShowTransactionHistory();
                        PauseForUser();
                        break;
                    case "5":
                        Console.Clear();
                        PromptForLoan();
                        PauseForUser();
                        break;
                    case "6":
                        Console.Clear();
                        Console.WriteLine("Thank you for using Debuggers Bank!");
                        Console.ReadKey(); 
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please select 1, 2, 3, 4, 5 or 6.");
                        PauseForUser();
                        break;
                }
            }
        }

        // Asks which accounts and how much, then puts the transfer in the waiting list.
        // The money does not move now. It moves when the scheduler runs (every 15 minutes).
        private void PromptForScheduledTransfer()
        {
            Console.WriteLine("Transfer money");
            Accounts.ShowAccounts();

            Console.Write("Enter the account ID from which to transfer: ");
            int sourceId;
            // "out _" means: we only want to know if the account exists, we don't need its balance.
            if (!int.TryParse(Console.ReadLine(), out sourceId) || !Accounts.TryGetAccountBalance(sourceId, out _))
            {
                Console.WriteLine("Invalid source account ID.");
                return;
            }

            Console.Write("Enter the destination account ID: ");
            int destinationId;
            if (!int.TryParse(Console.ReadLine(), out destinationId) || !Accounts.TryGetAccountBalance(destinationId, out _))
            {
                Console.WriteLine("Invalid destination account ID.");
                return;
            }

            if (sourceId == destinationId)
            {
                Console.WriteLine("The source and destination accounts must be different.");
                return;
            }

            decimal amount = ReadPositiveAmount("Enter an amount to transfer: ");

            // Schedule expects a double, so we convert the decimal with (double).
            scheduledTransactionService.Schedule(sourceId, destinationId, (double)amount);

            Console.WriteLine("Your transfer has been added to the queue.");
            Console.WriteLine("It will be processed within 15 minutes. Check the transaction history to see when it is done.");
        }

        // Uses the selected account balance as assets, checks eligibility, then deposits approved funds.
        private void PromptForLoan()
        {
            Console.WriteLine("Loan application");
            Accounts.ShowAccounts();

            int accountId;
            decimal totalAssets;
            while (true)
            {
                Console.Write("Enter the ID of the account for the loan: ");
                if (int.TryParse(Console.ReadLine(), out accountId) &&
                    Accounts.TryGetAccountBalance(accountId, out totalAssets))
                {
                    break;
                }

                Console.WriteLine("Enter a valid account ID from the list.");
            }

            Console.WriteLine($"Assets in the selected account: {totalAssets.ToString("F2", CultureInfo.CurrentCulture)} Kr");
            decimal existingDebt = ReadNonNegativeAmount("Enter your existing debt: ");
            decimal requestedLoan = ReadPositiveAmount("Enter the requested loan amount: ");

            decimal availableLoan = loanService.CalculateAvailableLoan(totalAssets, existingDebt);
            Console.WriteLine($"Available borrowing capacity: {availableLoan.ToString("F2", CultureInfo.CurrentCulture)} Kr");

            if (loanService.CanApproveLoan(totalAssets, existingDebt, requestedLoan))
            {
                decimal interestRate = loanService.CalculateInterestRate(requestedLoan);
                if (Accounts.DepositLoan(accountId, requestedLoan))
                {
                    Console.WriteLine($"Your loan is approved at an annual interest rate of {interestRate:P0}, and the funds have been added to the selected account.");
                }
                else
                {
                    Console.WriteLine("The loan was approved, but the funds could not be added to the account.");
                }
            }
            else
            {
                Console.WriteLine("Your loan request cannot be approved.");
            }
        }

        // Re-prompts until the user enters a valid amount that is zero or greater.
        private static decimal ReadNonNegativeAmount(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) && amount >= 0)
                {
                    return amount;
                }

                Console.WriteLine("Enter a valid non-negative amount.");
            }
        }

        // Re-prompts until the user enters a valid amount greater than zero.
        private static decimal ReadPositiveAmount(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) && amount > 0)
                {
                    return amount;
                }

                Console.WriteLine("Enter a valid amount greater than zero.");
            }
        }

        // Collects credentials and delegates user validation and creation to AdminService.
        private void PromptToCreateUser()
        {
            Console.Clear();
            Console.WriteLine("Create a user");
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? string.Empty;
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? string.Empty;

            adminService.CreateUser(username, password);
        }

        // Collects credentials and retries until login succeeds or the user returns to the previous menu.
        private bool PromptForLogin()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("       Debuggers Bank");
                Console.WriteLine("==============================");
                Console.Write("Username (or 'back' to return): ");
                string username = Console.ReadLine()?.Trim() ?? string.Empty;

                if (string.Equals(username, "back", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                Console.Write("Password: ");
                string password = Console.ReadLine() ?? string.Empty;

                if (authenticationService.Login(username, password))
                {
                    return true;
                }

                
                Console.WriteLine("Press Enter to try again...");
                Console.ReadLine();
            }
        }

        // Keeps operation results visible until the user is ready to return to the menu.
        private static void PauseForUser()
        {
            Console.WriteLine();
            Console.Write("Press Enter to return to the menu...");
            Console.ReadLine();
        }
    }
}
