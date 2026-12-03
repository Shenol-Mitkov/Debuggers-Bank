using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Debuggers_Bank.Entities
{
    internal partial class Accounts
    {

        // Displays each account's name, balance, and ID so the user can choose an account.
        public static void ShowAccounts()
        {
            if (UserAccounts.Count == 0)
            {
                Console.WriteLine("No accounts have been created.");
                return;
            }

            foreach (Accounts account in UserAccounts)
            {
                Console.WriteLine($"Account Name: {account.AccountName}");
                account.ShowAccountBalance();
                Console.WriteLine($"Account ID: {account._id}");
                Console.WriteLine();
            }
        }

        public virtual void ShowAccountBalance()
        {
            Console.WriteLine($"Account Balance: {_accountBalance.ToString("F2", CultureInfo.InvariantCulture)} Kr");
        }

        // Collects and validates account details before adding the new account to the shared list.
        public static void CreateAccount()
        {
            Console.Write("Would you like to create a new account? (y/n) ");
            ConsoleKeyInfo keyInfo;
            do
            {
                keyInfo = Console.ReadKey(true);
                if (keyInfo.Key != ConsoleKey.Y && keyInfo.Key != ConsoleKey.N)
                {
                    Console.Write("Please press y or n: ");
                }
            }
            while (keyInfo.Key != ConsoleKey.Y && keyInfo.Key != ConsoleKey.N);

            Console.WriteLine(keyInfo.KeyChar);
            if (keyInfo.Key == ConsoleKey.N)
            {
                return;
            }

            Console.Write("Enter the account name: ");
            string accountName = Console.ReadLine()?.Trim() ?? string.Empty;
            while (string.IsNullOrWhiteSpace(accountName))
            {
                Console.Write("Account name cannot be empty. Enter the account name: ");
                accountName = Console.ReadLine()?.Trim() ?? string.Empty;
            }

            double accountBalance;
            Console.Write("Enter the starting balance: ");
            while (!double.TryParse(
                       Console.ReadLine(),
                       NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
                       CultureInfo.InvariantCulture,
                       out accountBalance) ||
                   accountBalance < 0 || double.IsNaN(accountBalance) || double.IsInfinity(accountBalance))
            {
                Console.Write("Enter a valid non-negative balance: ");
            }

            int id = UserAccounts.Count + 1;
            new Accounts(accountName, accountBalance, id);
            Console.WriteLine("Account created successfully.");

            Console.WriteLine();
        }


        // Prints the recorded transfers, or explains when there are none to display.
        public static void ShowTransactionHistory()
        {
            if (TransactionHistory.Count == 0)
            {
                Console.WriteLine("No transactions have been made.");
                return;
            }
            foreach (var transaction in TransactionHistory)
            {
                Console.WriteLine($"Timestamp: {transaction.Timestamp}");
                Console.WriteLine($"From Account ID: {transaction.FromAccountId} ({transaction.FromAccountName})");
                Console.WriteLine($"To Account ID: {transaction.ToAccountId} ({transaction.ToAccountName})");
                Console.WriteLine($"Amount: {transaction.Amount.ToString("F2", CultureInfo.InvariantCulture)} Kr");
                Console.WriteLine();
            }
        }


    }
}
