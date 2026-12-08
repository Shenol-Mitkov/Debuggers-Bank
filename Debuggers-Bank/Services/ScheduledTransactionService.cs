using System;
using System.Collections.Generic;
using Debuggers_Bank.Entities;

namespace Debuggers_Bank.Services
{
    // This class keeps a list of transfers and runs them every 15 minutes.
    // Instead of moving money right away, a transfer is put in a waiting list first.
    internal class ScheduledTransactionService
    {
        // How often the waiting transfers are processed.
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(15);

        // The list of transfers that are waiting to be processed.
        private readonly List<PendingTransfer> waitingTransfers = new List<PendingTransfer>();

        // Becomes true when the owner starts the scheduler.
        private bool isStarted = false;

        // The last time the waiting transfers were processed.
        private DateTime lastRun;

        // Adds a transfer to the waiting list. It is NOT executed yet.
        public void Schedule(User fromUser, int fromAccountId, User toUser, int toAccountId, double amount)
        {
            PendingTransfer transfer = new PendingTransfer();
            transfer.FromUser = fromUser;
            transfer.FromAccountId = fromAccountId;
            transfer.ToUser = toUser;
            transfer.ToAccountId = toAccountId;
            transfer.Amount = amount;
            transfer.CreatedAt = DateTime.Now;

            waitingTransfers.Add(transfer);
        }

        // Starts the scheduler. From now on, waiting transfers run every 15 minutes.
        public void Start(User user)
        {
            // Role check: only the bank owner may decide when transactions run.
            // If the user is not the owner, we stop here and throw an error.
            if (user.Role != UserRole.Owner)
            {
                throw new UnauthorizedAccessException("Only the bank owner can start the scheduler.");
            }

            isStarted = true;
            lastRun = DateTime.Now;
        }

        // The menu calls this every time it is shown.
        // If 15 minutes have passed since the last run, the waiting transfers are processed.
        public void ProcessIfDue()
        {
            if (!isStarted)
            {
                return;
            }

            // Subtracting two DateTimes gives a TimeSpan: how much time has passed.
            TimeSpan timeSinceLastRun = DateTime.Now - lastRun;

            if (timeSinceLastRun >= Interval)
            {
                ProcessWaitingTransfers();
                lastRun = DateTime.Now;
            }
        }

        // Runs all waiting transfers now and then clears the list.
        // Returns a list of text lines, one per transfer, showing what happened.
        public List<string> ProcessWaitingTransfers()
        {
            List<string> results = new List<string>();

            // Go through each waiting transfer one by one.
            foreach (PendingTransfer transfer in waitingTransfers)
            {
                // TryTransfer returns true if it worked.
                // "out message" gives us back the text message from TryTransfer.
                bool success = Accounts.TryTransfer(
                    transfer.FromUser,
                    transfer.FromAccountId,
                    transfer.ToUser,
                    transfer.ToAccountId,
                    transfer.Amount,
                    out string message);

                results.Add(message);
            }

            // All waiting transfers have been handled, so empty the list.
            waitingTransfers.Clear();

            return results;
        }
    }

    // A small class that holds the information about one waiting transfer.
    // It only stores data. It has no methods, just fields.
    internal class PendingTransfer
    {
        public User FromUser = null!;
        public int FromAccountId;
        public User ToUser = null!;
        public int ToAccountId;
        public double Amount;
        public DateTime CreatedAt;
    }
}
