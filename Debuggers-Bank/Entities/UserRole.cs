namespace Debuggers_Bank.Entities
{
    // An enum is a fixed list of named choices.
    // A user can only be one of these three roles.
    internal enum UserRole
    {
        Customer,   // A normal bank customer
        Admin,      // Manages users and exchange rates
        Owner       // The bank owner, who controls when transactions run
    }
}
