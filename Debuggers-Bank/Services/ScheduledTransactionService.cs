using System;
using System.Collections.Generic;
using System.Threading;
using Debuggers_Bank.Entities;

namespace Debuggers_Bank.Services
{
    // This class keeps a list of transfers and runs them every 15 minutes.
    // Instead of moving money right away, a transfer is put in a waiting list first.
    internal class ScheduledTransactionService
    {
        // How often the waiting transfers are processed.
        // TimeSpan is a .NET type that stores a length of time. FromMinutes(15) means 15 minutes.
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

        // The list of transfers that are waiting to be processed.
        private readonly List<PendingTransfer> waitingTransfers = new List<PendingTransfer>();

        // A lock stops two parts of the code from changing the list at the same time.
        // The timer runs on its own thread, so this is needed.
        private readonly object listLock = new object();

        // The timer calls ProcessWaitingTransfers every 15 minutes.
        // It is null until Start() is called.
        private Timer? timer;

        // Adds a transfer to the waiting list. It is NOT executed yet.
        public void Schedule(int fromAccountId, int toAccountId, double amount)
        {
            PendingTransfer transfer = new PendingTransfer();
            transfer.FromAccountId = fromAccountId;
            transfer.ToAccountId = toAccountId;
            transfer.Amount = amount;
            transfer.CreatedAt = DateTime.Now;

            // "lock" lets only one thread at a time enter this block.
            lock (listLock)
            {
                waitingTransfers.Add(transfer);
            }
        }

        // Starts the timer. After 15 minutes it will process the waiting transfers,
        // and then again every 15 minutes after that.
        public void Start(User user)
        {
            // Role check: only the bank owner may decide when transactions run.
            // If the user is not the owner, we stop here and throw an error.
            if (user.Role != UserRole.Owner)
            {
                throw new UnauthorizedAccessException("Only the bank owner can start the scheduler.");
            }

            // If the timer already exists, do nothing so we don't start two timers.
            if (timer != null)
            {
                return;
            }

            // new Timer(method to call, state, first delay, repeat delay)
            // The "_" means "we don't need the state object", so it is ignored.
            timer = new Timer(_ => ProcessWaitingTransfers(), null, Interval, Interval);
        }

        // Runs all waiting transfers now and then clears the list.
        // Returns a list of text lines, one per transfer, showing what happened.
        public List<string> ProcessWaitingTransfers()
        {
            List<string> results = new List<string>();

            lock (listLock)
            {
                // Go through each waiting transfer one by one.
                foreach (PendingTransfer transfer in waitingTransfers)
                {
                    // TryTransfer returns true if it worked.
                    // "out message" gives us back the text message from TryTransfer.
                    bool success = Accounts.TryTransfer(
                        transfer.FromAccountId,
                        transfer.ToAccountId,
                        transfer.Amount,
                        out string message);

                    results.Add(message);
                }

                // All waiting transfers have been handled, so empty the list.
                waitingTransfers.Clear();
            }

            return results;
        }
    }

    // A small class that holds the information about one waiting transfer.
    // It only stores data. It has no methods, just fields.
    internal class PendingTransfer
    {
        public int FromAccountId;
        public int ToAccountId;
        public double Amount;
        public DateTime CreatedAt;
    }
}
