using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Debuggers_Bank.Entities
{
    internal partial class Accounts
    {
       

        // Returns an account balance for loan calculations, or false if the ID or balance is invalid.
        public static bool TryGetAccountBalance(User user, int accountId, out decimal balance)
        {
            Accounts? account = user.BankAccounts.Find(account => account._id == accountId);
            if (account is null)
            {
                balance = 0;
                return false;
            }

            account.ApplyAccruedInterest(DateTimeOffset.UtcNow);
            if (!decimal.TryParse(
                    account._accountBalance.ToString("R", CultureInfo.InvariantCulture),
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out balance))
            {
                balance = 0;
                return false;
            }

            return true;
        }

        // Adds approved loan funds to the selected account after checking the amount and overflow.
        public static bool DepositLoan(User user, int accountId, decimal amount)
        {
            if (amount <= 0 || !TryGetAccountBalance(user, accountId, out decimal balance))
            {
                return false;
            }

            Accounts account = user.BankAccounts.Find(account => account._id == accountId)!;
            if (amount > decimal.MaxValue - balance)
            {
                return false;
            }

            decimal updatedBalance = balance + amount;
            double updatedBalanceAsDouble = (double)updatedBalance;
            if (!double.IsFinite(updatedBalanceAsDouble))
            {
                return false;
            }

            account._accountBalance = updatedBalanceAsDouble;
            string details = $"Loan deposited into Account ID: {account._id} ({account.AccountName})";
            TransactionHistory.Add(new Transaction(DateTimeOffset.Now, "Loan", details, (double)amount, user));
            return true;
        }



        // Validates both accounts and the transfer amount before updating balances and recording history.
        public static void TransferMoney(User user)

        {
            if (user.BankAccounts.Count < 2)
            {
                Console.WriteLine("At least two accounts are required for a transfer.");
                return;
            }

            ShowAccounts(user);

            Console.Write("Enter the account ID from which to transfer: ");
            if (!int.TryParse(Console.ReadLine(), out int sourceId))
            {
                Console.WriteLine("Invalid source account ID.");
                return;
            }

            Console.Write("Enter the destination account ID: ");
            if (!int.TryParse(Console.ReadLine(), out int destinationId))
            {
                Console.WriteLine("Invalid destination account ID.");
                return;
            }

            Accounts? source = user.BankAccounts.Find(account => account._id == sourceId);
            Accounts? destination = user.BankAccounts.Find(account => account._id == destinationId);

            if (source is null)
            {
                Console.WriteLine("The source account could not be found.");
                return;
            }

            if (destination is null)
            {
                Console.WriteLine("The destination account could not be found.");
                return;
            }

            if (source == destination)
            {
                Console.WriteLine("The source and destination accounts must be different.");
                return;
            }

            source.ApplyAccruedInterest(DateTimeOffset.UtcNow);
            destination.ApplyAccruedInterest(DateTimeOffset.UtcNow);

            Console.Write("Enter an amount to transfer: ");
            if (!double.TryParse(
                    Console.ReadLine(),
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite,
                    CultureInfo.InvariantCulture,
                    out double amount) ||
                amount <= 0 ||
                double.IsNaN(amount) ||
                double.IsInfinity(amount))
            {
                Console.WriteLine("Enter a valid positive transfer amount.");
                return;
            }

            if (source._accountBalance < amount)
            {
                Console.WriteLine("Insufficient balance in the source account.");
                return;
            }

            if (!TryTransfer(user, sourceId, user, destinationId, amount, out string message))
            {
                Console.WriteLine(message);
                return;
            }



            Console.WriteLine(
                $"Successfully transferred {amount.ToString("F2", CultureInfo.InvariantCulture)} Kr " +
                $"from account {sourceId} to account {destinationId}.");
        }

        public virtual void ShowAccountBalance()
        {
            ApplyAccruedInterest(DateTimeOffset.UtcNow);
            Console.WriteLine($"Account Balance: {_accountBalance.ToString("F2", CultureInfo.InvariantCulture)} Kr");
        }

        public void AccountCurrencyConvert()
        {
            Console.WriteLine($"Account Balance: {_accountBalance.ToString("F2", CultureInfo.InvariantCulture)} $");
        }

    }
}
