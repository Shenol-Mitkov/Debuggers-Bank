# UML – Scheduled transactions

User story: *"Som bankägare vill jag inte att transaktioner sker direkt när användarna lägger in dem utan istället var 15e minut så att vi har kontroll på när de sker."*

Matches the code on `main` at commit `271db74` ("Gjorde en Startup klass där programmet börjar").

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

**How to read it**

| Symbol | Meaning |
|---|---|
| `+` / `-` | public / private |
| `$` (underlined) | `static`: belongs to the class, not to one object |
| `*--` (filled diamond) | **composition**: the owner keeps the parts. The scheduler owns its `PendingTransfer`s, and a `User` owns their `BankAccounts` |
| `-->` (solid arrow) | **association**: a field points to the other class (for example `Menu.currentUser`) |
| `..>` (dashed arrow) | **dependency**: uses or creates the other class, but doesn't keep it in a field |
| `1` / `0..*` | one ... has zero or more ... |

## Sequence diagram

```mermaid
sequenceDiagram
    participant Program
    participant Startup
    actor Customer
    participant Menu
    participant Scheduler as ScheduledTransactionService
    participant Accounts

    Program->>Startup: Start()
    Startup->>Scheduler: Start(bankOwner)
    Note over Scheduler: Role must be Owner,<br/>otherwise UnauthorizedAccessException
    Startup->>Menu: ShowMenu()

    Customer->>Menu: 3. Transfer money
    alt 1. Between my accounts
        Menu->>Menu: PromptForScheduledTransfer(currentUser)
    else 2. To another user
        Menu->>Menu: PromptForUserTransfer() picks recipient
        Menu->>Menu: PromptForScheduledTransfer(recipient)
    end
    Menu->>Scheduler: Schedule(currentUser, fromId, toUser, toId, amount)
    Note over Scheduler: Transfer waits in the list.<br/>No money moves yet.

    loop Every time the bank menu is shown
        Menu->>Scheduler: ProcessIfDue()
        alt 15 minutes have passed since lastRun
            Scheduler->>Scheduler: ProcessWaitingTransfers()
            Scheduler->>Accounts: TryTransfer(fromUser, fromId, toUser, toId, amount, out message)
            Accounts-->>Scheduler: true / false + message
            Scheduler->>Scheduler: Clear waiting list, lastRun = now
        else Less than 15 minutes
            Note over Scheduler: Do nothing
        end
    end

    Customer->>Menu: 4. Show transaction history
    Menu->>Accounts: ShowTransactionHistory(currentUser)
```
