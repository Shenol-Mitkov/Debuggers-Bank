# Debuggers Bank

A console banking application built in C# (.NET 10) by the Debuggers team, as a group project for our OOP and agile courses.

## Features
- Log in with a unique username and password. An account is locked after 3 failed attempts.
- Admins can create new users.
- Customers can see their accounts and balances, and open new accounts (including a savings account with interest and a travel account shown in another currency).
- Transfer money between your own accounts or to other customers.
- Transfers are not executed immediately. They are queued and processed every 15 minutes, so the bank controls when money moves.
- Apply for a loan: a customer can borrow at most 5x the money they have in the bank, and sees the interest rate directly.
- Transaction history for each user.

## How to run
```
cd Debuggers-Bank
dotnet run
```

## Code structure

**Program.cs**: The entry point. `Main` only creates a `Startup` object and starts it (no logic in Main).

### Entities
| Class | Responsibility |
|---|---|
| `Startup` | Creates all services, the default users and the bank owner, starts the transaction scheduler and opens the menu. |
| `Menu` | All console menus: login, admin menu (create users) and bank menu (accounts, transfers, history, loans). |
| `User` | A bank user: username, password, failed login attempts, locked status, role and their list of bank accounts. |
| `UserRole` | Enum with the roles `Customer`, `Admin` and `Owner`. |
| `Accounts` | A bank account with name, ID and balance. Split into partial files: `Accounts.cs` (data and account types), `Accounts.Functionality.cs` (show, create, transfer, history) and `Accounts.Specifics.cs` (balance lookup, loan deposits, currency display). Contains the subclasses `TravelAccount` and `SavingsAccount`. |

### Services
| Class | Responsibility |
|---|---|
| `AdminService` | Creates users. Only admins are allowed to create users. |
| `AuthenticationService` | Handles login, account lockout after 3 failed attempts, and finding users. |
| `LoanService` | Calculates how much a customer can borrow (max 5x their assets) and the interest rate. |
| `ExchangeRateService` | Stores exchange rates and converts between currencies. Only admins and the owner can update rates. |
| `ScheduledTransactionService` | Keeps a waiting list of transfers (`PendingTransfer`) and processes them every 15 minutes. Only the bank owner can start it. |

### Models
| Class | Responsibility |
|---|---|
| `ExchangeRate` | Data for one exchange rate: from currency, to currency, rate and when it was updated. |


## UML
See [Docs/UML-Scheduler.md](Debuggers-Bank/Docs/UML-Scheduler.md) for the class diagram and sequence diagram.

## Scrum board
Our Trello board: https://trello.com/b/sKdhXBKG/debuggersbank

## Team
- Shenol
- Omar
- Farid
