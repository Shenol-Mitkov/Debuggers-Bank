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

        // Moves money from one account to another right now.
        // Returns true if the transfer worked, false if it did not.
        // "out message" is a way to send a text back to the caller, so the caller can print it.
        // Used by ScheduledTransactionService.
        public static bool TryTransfer(int sourceId, int destinationId, double amount, out string message)
        {
            // You cannot send money to the same account.
            if (sourceId == destinationId)
            {
                message = "The source and destination accounts must be different.";
                return false;
            }

            // Find the account objects that have these IDs.
            // Find returns null if no account has that ID.
            Accounts? source = UserAccounts.Find(account => account._id == sourceId);
            Accounts? destination = UserAccounts.Find(account => account._id == destinationId);

            if (source is null)
            {
                message = "The source account could not be found.";
                return false;
            }

            if (destination is null)
            {
                message = "The destination account could not be found.";
                return false;
            }

            if (amount <= 0 || double.IsNaN(amount) || double.IsInfinity(amount))
            {
                message = "Enter a valid positive transfer amount.";
                return false;
            }

            if (source._accountBalance < amount)
            {
                message = "Insufficient balance in the source account.";
                return false;
            }

            source._accountBalance -= amount;
            destination._accountBalance += amount;

            string details = $"From Account ID: {source._id} ({source.AccountName}); " +
                             $"To Account ID: {destination._id} ({destination.AccountName})";
            TransactionHistory.Add(new Transaction(DateTimeOffset.Now, "Transfer", details, amount));

            message = $"Successfully transferred {amount.ToString("F2", CultureInfo.InvariantCulture)} Kr " +
                      $"from account {sourceId} to account {destinationId}.";
            return true;
        }

        // Prints recorded transfers and loans, or explains when there are none to display.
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
                Console.WriteLine($"Type: {transaction.Type}");
                Console.WriteLine(transaction.Details);
                Console.WriteLine($"Amount: {transaction.Amount.ToString("F2", CultureInfo.InvariantCulture)} Kr");
                Console.WriteLine();
            }
        }


    }
}
