using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Debuggers_Bank.Entities
{
    internal partial class Accounts
    {

        // Displays the selected user's accounts so the user can choose an account.
        public static void ShowAccounts(User user)
        {
            if (user.BankAccounts.Count == 0)
            {
                Console.WriteLine("No accounts have been created.");
                return;
            }

            foreach (Accounts account in user.BankAccounts)
            {
                Console.WriteLine($"Account Name: {account.AccountName}");
                account.ShowAccountBalance();
                Console.WriteLine($"Account ID: {account._id}");
                Console.WriteLine();
            }
        }



        // Collects the account type and details before adding the new account to its owner's list.
        public static void CreateAccount(User user)
        {
            Console.WriteLine("Create a new account");
            Console.WriteLine("1. Standard account");
            Console.WriteLine("2. Savings account");
            Console.WriteLine("3. Cancel");
            Console.Write("Select an option: ");

            string? selection = Console.ReadLine()?.Trim();
            if (selection == "3")
            {
                return;
            }

            if (selection != "1" && selection != "2")
            {
                Console.WriteLine("Invalid account type selection.");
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

            int id = user.BankAccounts.Count + 1;
            if (selection == "1")
            {
                user.BankAccounts.Add(new Accounts(accountName, accountBalance, id));
                Console.WriteLine("Account created successfully.");
            }
            else
            {
                user.BankAccounts.Add(new SavingsAccount(accountName, accountBalance, id));
                Console.WriteLine("Savings account created successfully.");
                Console.WriteLine($"Annual interest rate: {SavingsAccountAnnualInterestRatePercent.ToString("F2", CultureInfo.InvariantCulture)}%");
            }
            Console.WriteLine();
        }

        // Moves money from one account to another right now.
        // Returns true if the transfer worked, false if it did not.
        // "out message" is a way to send a text back to the caller, so the caller can print it.
        // Used by ScheduledTransactionService.
        public static bool TryTransfer(User sourceOwner, int sourceId, User destinationOwner, int destinationId, double amount, out string message)
        {
            // You cannot send money to the same account.
            if (sourceOwner == destinationOwner && sourceId == destinationId)
            {
                message = "The source and destination accounts must be different.";
                return false;
            }

            // Find the account objects that have these IDs.
            // Find returns null if no account has that ID.
            Accounts? source = sourceOwner.BankAccounts.Find(account => account._id == sourceId);
            Accounts? destination = destinationOwner.BankAccounts.Find(account => account._id == destinationId);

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

            source.ApplyAccruedInterest(DateTimeOffset.UtcNow);
            destination.ApplyAccruedInterest(DateTimeOffset.UtcNow);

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

            double updatedDestinationBalance = destination._accountBalance + amount;
            if (!double.IsFinite(updatedDestinationBalance))
            {
                message = "The destination account balance would exceed the supported limit.";
                return false;
            }

            source._accountBalance -= amount;
            destination._accountBalance = updatedDestinationBalance;

            string details = $"From {sourceOwner.Username}, Account ID: {source._id} ({source.AccountName}); " +
                             $"To {destinationOwner.Username}, Account ID: {destination._id} ({destination.AccountName})";
            DateTimeOffset timestamp = DateTimeOffset.Now;
            string transactionType = sourceOwner == destinationOwner ? "Transfer" : "Transfer sent";
            TransactionHistory.Add(new Transaction(timestamp, transactionType, details, amount, sourceOwner));
            if (sourceOwner != destinationOwner)
            {
                TransactionHistory.Add(new Transaction(timestamp, "Transfer received", details, amount, destinationOwner));
            }

            message = $"Successfully transferred {amount.ToString("F2", CultureInfo.InvariantCulture)} Kr " +
                      $"from account {sourceId} to account {destinationId}.";
            return true;
        }

        // Prints the selected user's recorded transfers and loans.
        public static void ShowTransactionHistory(User user)
        {
            List<Transaction> userTransactions = TransactionHistory.FindAll(transaction => transaction.Owner == user);
            if (userTransactions.Count == 0)
            {
                Console.WriteLine("No transactions have been made.");
                return;
            }
            foreach (var transaction in userTransactions)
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
