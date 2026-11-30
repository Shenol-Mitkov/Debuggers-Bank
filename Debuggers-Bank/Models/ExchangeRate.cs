using System;
using System.Collections.Generic;
using System.Text;

namespace Debuggers_Bank.Models
{
    internal class ExchangeRate
    {
        public string FromCurrency { get; set; } = string.Empty;

        public string ToCurrency { get; set; } = string.Empty;

        public decimal Rate { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
