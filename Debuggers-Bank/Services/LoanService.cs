using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Services
{
    internal class LoanService
    {
        private const decimal LoanMultiplier = 5m; // Multiplier for calculating maximum debt based on total assets
        private const decimal InterestRateThreshold = 10_000m; // Threshold for determining interest rate
        private const decimal StandardInterestRate = 0.05m; // 5% interest rate for loans up to 10,000kr
        private const decimal HighInterestRate = 0.07m; // 7% interest rate for loans above 10,000kr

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

