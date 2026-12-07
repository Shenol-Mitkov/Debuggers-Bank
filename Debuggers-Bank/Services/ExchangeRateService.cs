using Debuggers_Bank.Entities;
using Debuggers_Bank.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Services
{
    internal class ExchangeRateService
    {
        private readonly Dictionary<(string From, string To), ExchangeRate> _exchangeRates = new();

        // Only admins and the owner may change exchange rates.
        public void UpdateExchangeRate(
            User user,
            string fromCurrency,
            string toCurrency,
            decimal rate)
        {
            // Role check: customers are not allowed to change rates.
            if (user.Role != UserRole.Admin && user.Role != UserRole.Owner)
            {
                throw new UnauthorizedAccessException("Only an admin or the owner can update exchange rates.");
            }

            if (string.IsNullOrWhiteSpace(fromCurrency) ||
                string.IsNullOrWhiteSpace(toCurrency))
            {
                throw new ArgumentException(
                    "Currency codes cannot be empty.");
            }

            if (rate <= 0)
            {
                throw new ArgumentException("Exchange rate must be greater than zero.");
            }

            fromCurrency = fromCurrency.Trim().ToUpperInvariant();
            toCurrency = toCurrency.Trim().ToUpperInvariant();

            var exchangeRate = new ExchangeRate
            {
                FromCurrency = fromCurrency,
                ToCurrency = toCurrency,
                Rate = rate,
                UpdatedAt = DateTime.UtcNow
            };

            _exchangeRates[(fromCurrency, toCurrency)] = exchangeRate;
        }

        public ExchangeRate GetExchangeRate(string fromCurrency,string toCurrency)
        {
            fromCurrency = fromCurrency.Trim().ToUpperInvariant();
            toCurrency = toCurrency.Trim().ToUpperInvariant();

            if (_exchangeRates.TryGetValue((fromCurrency, toCurrency),out ExchangeRate? exchangeRate))
            {
                return exchangeRate;
            }

            throw new InvalidOperationException($"Exchange rate from {fromCurrency} " +$"to {toCurrency} was not found.");
        }

        public decimal ConvertCurrency(
            decimal amount,
            string fromCurrency,
            string toCurrency)
        {
            if (amount < 0)
            {
                throw new ArgumentException( "Amount cannot be negative.");
            }

            if (fromCurrency == toCurrency)
            {
                return amount;
            }

            ExchangeRate exchangeRate = GetExchangeRate(fromCurrency, toCurrency);

            decimal convertedAmount = amount * exchangeRate.Rate;

            return Math.Round(convertedAmount, 2, MidpointRounding.ToEven);
        }

    }
}
