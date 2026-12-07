using System;
using System.Collections.Generic;
using System.Threading;
using Debuggers_Bank.Entities;

namespace Debuggers_Bank.Services
{
    // Queues transfers and processes all pending ones every 15 minutes,
    // so the bank controls when money actually moves.
    internal class ScheduledTransactionService : IDisposable
    {
        public static readonly TimeSpan ProcessingInterval = TimeSpan.FromMinutes(15);

        private readonly Queue<PendingTransaction> _pending = new Queue<PendingTransaction>();
        private readonly object _lock = new object();
        private readonly Action<string>? _log;
        private Timer? _timer;

        // log receives one line per processed transaction. Pass null to stay silent.
        public ScheduledTransactionService(Action<string>? log = null)
        {
            _log = log;
        }

        public int PendingCount
        {
            get
            {
                lock (_lock)
                {
                    return _pending.Count;
                }
            }
        }

        // Adds a transfer to the queue. It is not executed until the next processing run.
        public void Schedule(int sourceId, int destinationId, double amount)
        {
            if (sourceId == destinationId)
            {
                throw new ArgumentException("The source and destination accounts must be different.");
            }

            if (amount <= 0 || double.IsNaN(amount) || double.IsInfinity(amount))
            {
                throw new ArgumentException("Transfer amount must be a positive number.");
            }

            lock (_lock)
            {
                _pending.Enqueue(new PendingTransaction(sourceId, destinationId, amount, DateTimeOffset.Now));
            }
        }

        // Starts the 15-minute processing cycle. The first run happens after one interval.
        public void Start()
        {
            if (_timer is not null)
            {
                return;
            }

            _timer = new Timer(_ => ProcessPending(), null, ProcessingInterval, ProcessingInterval);
        }

        public void Stop()
        {
            _timer?.Dispose();
            _timer = null;
        }

        // Executes every pending transaction now and returns one result line per transaction.
        // Transactions that fail (for example, insufficient funds) are removed from the queue and reported.
        public IReadOnlyList<string> ProcessPending()
        {
            List<PendingTransaction> batch;
            lock (_lock)
            {
                batch = new List<PendingTransaction>(_pending);
                _pending.Clear();
            }

            var results = new List<string>(batch.Count);
            foreach (PendingTransaction transaction in batch)
            {
                bool success = Accounts.TryTransfer(
                    transaction.SourceId,
                    transaction.DestinationId,
                    transaction.Amount,
                    out string message);

                string line = $"[{DateTimeOffset.Now:HH:mm}] (scheduled {transaction.ScheduledAt:HH:mm}) {message}";
                results.Add(line);
                _log?.Invoke(line);
            }

            return results;
        }

        public void Dispose()
        {
            Stop();
        }

        private sealed record PendingTransaction(int SourceId, int DestinationId, double Amount, DateTimeOffset ScheduledAt);
    }
}
