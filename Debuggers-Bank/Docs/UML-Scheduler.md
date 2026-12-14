# UML – Scheduled transactions

User story: *"Som bankägare vill jag inte att transaktioner sker direkt när användarna lägger in dem utan istället var 15e minut så att vi har kontroll på när de sker."*

## Class diagram

```mermaid
classDiagram
    direction TB

    class Program {
        -Main()$ void
    }

    class Startup {
        +Start() void
    }

    class Menu {
        -ScheduledTransactionService scheduledTransactionService
        -AuthenticationService authenticationService
        -User currentUser
        +ShowMenu() void
        -ShowBankMenu() void
        -PromptForTransfer() void
        -PromptForUserTransfer() void
        -PromptForScheduledTransfer(User destinationUser) void
    }

    class ScheduledTransactionService {
        -TimeSpan Interval$
        -List~PendingTransfer~ waitingTransfers
        -bool isStarted
        -DateTime lastRun
        +Schedule(User fromUser, int fromAccountId, User toUser, int toAccountId, double amount) void
        +Start(User user) void
        +ProcessIfDue() void
        +ProcessWaitingTransfers() List~string~
    }

    class PendingTransfer {
        +User FromUser
        +int FromAccountId
        +User ToUser
        +int ToAccountId
        +double Amount
        +DateTime CreatedAt
    }

    class Accounts {
        -List~Transaction~ TransactionHistory$
        -int _id
        -double _accountBalance
        +string AccountName
        +TryTransfer(User sourceOwner, int sourceId, User destinationOwner, int destinationId, double amount, out string message)$ bool
        +TryGetAccountBalance(User user, int accountId, out decimal balance)$ bool
        +ShowAccounts(User user)$ void
        +ShowTransactionHistory(User user)$ void
    }

    class User {
        +string Username
        +string Password
        +List~Accounts~ BankAccounts
        +int FailedLoginAttempts
        +bool IsLocked
        +UserRole Role
    }

    class UserRole {
        <<enumeration>>
        Customer
        Admin
        Owner
    }

    Program ..> Startup : creates
    Startup ..> ScheduledTransactionService : creates and starts
    Startup ..> Menu : creates
    Startup ..> User : creates bank owner
    Menu --> ScheduledTransactionService : uses
    Menu --> User : currentUser
    Menu ..> Accounts : shows accounts / history
    ScheduledTransactionService "1" *-- "0..*" PendingTransfer : waitingTransfers
    PendingTransfer --> User : FromUser / ToUser
    ScheduledTransactionService ..> Accounts : calls TryTransfer
    ScheduledTransactionService ..> User : checks Role in Start
    User "1" *-- "0..*" Accounts : BankAccounts
    User --> UserRole : has
```

            Note over Scheduler: Do nothing
        end
    end

    Customer->>Menu: 4. Show transaction history
    Menu->>Accounts: ShowTransactionHistory(currentUser)
```
