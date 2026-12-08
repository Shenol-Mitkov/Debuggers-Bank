using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;


namespace Debuggers_Bank.Entities
{
    internal partial class Accounts
    {
        private readonly int _id;
        private double _accountBalance;

        public string AccountName { get; set; }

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

        private sealed record Transaction(DateTimeOffset Timestamp, string Type, string Details, double Amount, User Owner);

        private static readonly List<Transaction> TransactionHistory = new List<Transaction>();



    }
}
