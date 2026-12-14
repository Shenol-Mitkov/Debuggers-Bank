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
        private User? currentUser;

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

                // Print the bank logo.
                // The @ before the string makes it a "verbatim string":
                // backslashes (\) are printed as they are, and the text can span several lines.
                Console.WriteLine(@"
 ____         _                                               ____                 _
|  _ \   ___ | |__   _   _   __ _   __ _   ___  _ __  ___    | __ )   __ _  _ __  | | __
| | | | / _ \| '_ \ | | | | / _` | / _` | / _ \| '__|/ __|   |  _ \  / _` || '_ \ | |/ /
| |_| ||  __/| |_) || |_| || (_| || (_| ||  __/| |   \__ \   | |_) || (_| || | | ||   <
|____/  \___||_.__/  \__,_| \__, | \__, | \___||_|   |___/   |____/  \__,_||_| |_||_|\_\
                            |___/  |___/
");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Log in");
                Console.WriteLine("2. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        if (PromptForLogin())
                        {
                            if (CurrentUser.Role == UserRole.Admin)
                            {
                                ShowAdminMenu();
                            }
                            else
                            {
                                ShowBankMenu();
                                return;
                            }

                        }
                        break;                
                    case "2":
                        Console.WriteLine("Thank you for using Debuggers Bank!");
                        return;
                    default:
                        Console.WriteLine("Invalid option.Please select 1 or 2 .");
                        PauseForUser();
                        break;
                }
            }
        }

        // Routes each logged-in user's selection to the corresponding account or loan operation.

        private void ShowAdminMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("          Admin Menu");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Create a user");
                Console.WriteLine("2. Log out");
                Console.WriteLine("==============================");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Clear();
                        PromptToCreateUser();
                        PauseForUser();
                        break;

                    case "2":
                        currentUser = null;
                        return;

                    default:
                        Console.WriteLine("Invalid option.Please select 1 or 2.");
                        PauseForUser();
                        break;
                }

            }
        }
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
                Console.WriteLine("3. Transfer money");
                Console.WriteLine("4. Show transaction history");
                Console.WriteLine("5. Apply for a loan");
                Console.WriteLine("6. Exit");
                Console.WriteLine("==============================");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Clear();
                        Accounts.CreateAccount(CurrentUser);
                        PauseForUser();
                        break;
                    case "2":
                        Console.Clear();
                        Accounts.ShowAccounts(CurrentUser);
                        PauseForUser();
                        break;
                    case "3":
                        Console.Clear();
                        PromptForTransfer();
                        PauseForUser();
                        break;
                    case "4":
                        Console.Clear();
                        Accounts.ShowTransactionHistory(CurrentUser);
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

        private User CurrentUser => currentUser ?? throw new InvalidOperationException("No user is currently logged in.");

        private void PromptForTransfer()
        {
            while (true)
            {
                Console.WriteLine("Transfer money");
                Console.WriteLine("1. Transfer between my accounts");
                Console.WriteLine("2. Transfer to another user");
                Console.WriteLine("3. Back to main menu");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Clear();
                        PromptForScheduledTransfer(CurrentUser);
                        return;
                    case "2":
                        PromptForUserTransfer();
                        return;
                    case "3":
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please select 1, 2 or 3.");
                        break;
                }
            }
        }

        private void PromptForUserTransfer()
        {
            List<User> recipients = authenticationService.GetOtherUsers(CurrentUser);
            if (recipients.Count == 0)
            {
                Console.WriteLine("There are no other users to transfer money to.");
                return;
            }

            Console.Clear();
            Console.WriteLine("Transfer to another user");
            Console.WriteLine("Step 1 of 3: Select a recipient");
            Console.WriteLine();
            for (int i = 0; i < recipients.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {recipients[i].Username}");
            }

            int recipientSelection;
            while (true)
            {
                Console.Write("Enter the recipient number: ");
                if (int.TryParse(Console.ReadLine(), out recipientSelection) &&
                    recipientSelection >= 1 && recipientSelection <= recipients.Count)
                {
                    break;
                }

                Console.WriteLine("Select a valid recipient number.");
            }

            User recipient = recipients[recipientSelection - 1];
            PromptForScheduledTransfer(recipient);
        }

        // The money moves when the scheduler processes the transfer, within 15 minutes.
        private void PromptForScheduledTransfer(User destinationUser)
        {
            int sourceId;
            int destinationId;
            if (CurrentUser == destinationUser)
            {
                Console.WriteLine("Select the account to transfer from:");
                Accounts.ShowAccounts(CurrentUser);
                sourceId = PromptForAccountId(CurrentUser, "Enter your source account ID: ");

                Console.WriteLine("Select the account to transfer to:");
                Accounts.ShowAccounts(destinationUser);
                destinationId = PromptForAccountId(destinationUser, "Enter the destination account ID: ");
            }
            else
            {
                Console.Clear();
                Console.WriteLine($"Transfer to {destinationUser.Username}");
                Console.WriteLine("Step 2 of 3: Select their destination account");
                Console.WriteLine();
                Accounts.ShowAccounts(destinationUser);
                destinationId = PromptForAccountId(destinationUser, "Enter the destination account ID: ");

                Console.Clear();
                Console.WriteLine($"Transfer to {destinationUser.Username}");
                Console.WriteLine("Step 3 of 3: Select your source account");
                Console.WriteLine();
                Accounts.ShowAccounts(CurrentUser);
                sourceId = PromptForAccountId(CurrentUser, "Enter your source account ID: ");
            }

            if (CurrentUser == destinationUser && sourceId == destinationId)
            {
                Console.WriteLine("The source and destination accounts must be different.");
                return;
            }

            decimal amount = ReadPositiveAmount("Enter an amount to transfer: ");
            scheduledTransactionService.Schedule(CurrentUser, sourceId, destinationUser, destinationId, (double)amount);

            Console.WriteLine("Your transfer has been added to the queue.");
            Console.WriteLine("It will be processed within 15 minutes. Check the transaction history to see when it is done.");
        }

        private static int PromptForAccountId(User user, string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int accountId) &&
                    Accounts.TryGetAccountBalance(user, accountId, out _))
                {
                    return accountId;
                }

                Console.WriteLine("Enter a valid account ID from the list.");
            }
        }

        // Uses the selected account balance as assets, checks eligibility, then deposits approved funds.
        private void PromptForLoan()
        {
            Console.WriteLine("Loan application");
            Accounts.ShowAccounts(CurrentUser);

            int accountId;
            decimal totalAssets;
            while (true)
            {
                Console.Write("Enter the ID of the account for the loan: ");
                if (int.TryParse(Console.ReadLine(), out accountId) &&
                    Accounts.TryGetAccountBalance(CurrentUser, accountId, out totalAssets))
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
                if (Accounts.DepositLoan(CurrentUser, accountId, requestedLoan))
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

            adminService.CreateUser(CurrentUser, username, password);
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
                    currentUser = authenticationService.FindUser(username);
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
