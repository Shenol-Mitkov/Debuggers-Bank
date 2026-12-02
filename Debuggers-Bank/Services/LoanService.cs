using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Services
{
    internal class LoanService
    {
        private const decimal LoanMultiplier = 3m;
        private const decimal InterestRateThreshold = 10_000m;
        private const decimal StandardInterestRate = 0.05m;
        private const decimal HighInterestRate = 0.07m;

        public decimal CalculateInterestRate(decimal requestedLoan)
        {
            if (requestedLoan <= 0)
            {
                throw new ArgumentException("Requested loan must be greater than zero.");
            }

            return requestedLoan <= InterestRateThreshold
                ? StandardInterestRate
                : HighInterestRate;
        }

        // Calculate the maximum total debt
        public decimal CalculateMaximumDebt(decimal totalAssets)
        {
            if (totalAssets < 0)
            {
                throw new ArgumentException("Total assets cannot be negative.");
            }

            return totalAssets * LoanMultiplier;
        }

        // Calculate the remaining borrowing capacity
        public decimal CalculateAvailableLoan(decimal totalAssets,decimal existingDebt)
        {
            if (existingDebt < 0)
            {
                throw new ArgumentException("Existing debt cannot be negative.");
            }

            decimal maximumDebt = CalculateMaximumDebt(totalAssets);

            decimal availableLoan = maximumDebt - existingDebt;

            return Math.Max(0m, availableLoan);
        }

        // Check whether a loan can be approved
        public bool CanApproveLoan(decimal totalAssets, decimal existingDebt, decimal requestedLoan)
        {
            if (requestedLoan <= 0)
            {
                return false;
            }
            decimal availableLoan = CalculateAvailableLoan(totalAssets,existingDebt);
            return requestedLoan <= availableLoan;
        }
    }
}

