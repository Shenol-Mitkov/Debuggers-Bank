using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


namespace Debuggers_Bank.Entities
{
    internal partial class Accounts
    {
        private const decimal SavingsAccountAnnualInterestRatePercent = 1.64m;

        private readonly int _id;
        private double _accountBalance;

        public string AccountName { get; set; }

        public virtual void ApplyAccruedInterest(DateTimeOffset now)
        {
        }

        private Accounts(string accountname, double accountbalance, int id)
        {
            AccountName = accountname;
            _accountBalance = accountbalance;
            _id = id;
        }

        public static void CreateDefaultAccounts(User user)
        {
            user.BankAccounts.Add(new Accounts("Main account", 1000, 1));
            user.BankAccounts.Add(new Accounts("Investment Account", 3120, 2));
            user.BankAccounts.Add(new TravelAccount("Travel Account", 2500, 3));
        }

        private sealed class TravelAccount : Accounts
        {
            public TravelAccount(string accountName, double accountBalance, int id)
                : base(accountName, accountBalance, id)
            {
            }

            public override void ShowAccountBalance()
            {
                AccountCurrencyConvert();
            }
        }

        private sealed class SavingsAccount : Accounts
        {
            private readonly decimal annualInterestRate;
            private DateTimeOffset lastInterestCalculation;

            public SavingsAccount(string accountName, double accountBalance, int id)
                : base(accountName, accountBalance, id)
            {
                annualInterestRate = SavingsAccountAnnualInterestRatePercent / 100m;
                lastInterestCalculation = DateTimeOffset.UtcNow;
            }

            public override void ApplyAccruedInterest(DateTimeOffset now)
            {
                TimeSpan elapsed = now - lastInterestCalculation;
                if (elapsed <= TimeSpan.Zero)
                {
                    return;
                }

                double growthFactor = Math.Pow(
                    1 + (double)annualInterestRate,
                    elapsed.TotalDays / 365.2425);
                double updatedBalance = _accountBalance * growthFactor;
                if (!double.IsFinite(updatedBalance))
                {
                    throw new InvalidOperationException("Savings account interest exceeded the supported balance limit.");
                }

                _accountBalance = updatedBalance;
                lastInterestCalculation = now;
            }

            public override void ShowAccountBalance()
            {
                base.ShowAccountBalance();
                Console.WriteLine($"Annual interest rate: {annualInterestRate:P2}");
            }
        }

        private sealed record Transaction(DateTimeOffset Timestamp, string Type, string Details, double Amount, User Owner);

        private static readonly List<Transaction> TransactionHistory = new List<Transaction>();



    }
}
