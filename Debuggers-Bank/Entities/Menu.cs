using Debuggers_Bank.Services;

namespace Debuggers_Bank.Entities
{
    internal class Menu
    {
        private readonly AdminService adminService;
        private readonly AuthenticationService authenticationService;

        public Menu(AdminService adminService, AuthenticationService authenticationService)
        {
            this.adminService = adminService;
            this.authenticationService = authenticationService;
        }

        public void ShowMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("       Debuggers Bank");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Log in");
                Console.WriteLine("2. Create a user");
                Console.WriteLine("3. Exit");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        if (Login())
                        {
                            ShowBankMenu();
                            return;
                        }
                        break;
                    case "2":
                        CreateUser();
                        PauseForUser();
                        break;
                    case "3":
                        Console.WriteLine("Thank you for using Debuggers Bank!");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please select 1, 2 or 3.");
                        PauseForUser();
                        break;
                }
            }
        }

        private void ShowBankMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("       Debuggers Bank");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Create a new account");
                Console.WriteLine("2. Show all accounts");
                Console.WriteLine("3. Transfer money between accounts");
                Console.WriteLine("4. Show transaction history");
                Console.WriteLine("5. Exit");
                Console.WriteLine("==============================");
                Console.Write("Select an option: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Clear();
                        Accounts.CreateAccount();
                        PauseForUser();
                        break;
                    case "2":
                        Console.Clear();
                        Accounts.ShowAccounts();
                        PauseForUser();
                        break;
                    case "3":
                        Console.Clear();
                        Accounts.TransferMoney();
                        PauseForUser();
                        break;
                    case "4":
                        Console.Clear();
                        Accounts.ShowTransactionHistory();
                        PauseForUser();
                        break;
                    case "5":
                        Console.Clear();
                        Console.WriteLine("Thank you for using Debuggers Bank!");
                        Console.ReadKey(); 
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please select 1, 2, 3, 4 or 5.");
                        PauseForUser();
                        break;
                }
            }
        }

        private void CreateUser()
        {
            Console.Clear();
            Console.WriteLine("       Create a user");
            Console.Write("Username: ");
            string username = Console.ReadLine() ?? string.Empty;
            Console.Write("Password: ");
            string password = Console.ReadLine() ?? string.Empty;

            if (adminService.UsernameExists(username))
            {
                Console.WriteLine("Username already exists!");
                return;
            }

            adminService.CreateUser(username, password);
        }

        private bool Login()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("       Debuggers Bank");
                Console.WriteLine("==============================");
                Console.Write("Username (or 'back' to return): ");
                string username = Console.ReadLine()?.Trim() ?? string.Empty;

                if (string.Equals(username, "back", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }

                Console.Write("Password: ");
                string password = Console.ReadLine() ?? string.Empty;

                if (authenticationService.Login(username, password))
                {
                    return true;
                }

                Console.WriteLine("Invalid username or password, or account is locked.");
                Console.WriteLine("Press Enter to try again...");
                Console.ReadLine();
            }
        }

        private static void PauseForUser()
        {
            Console.WriteLine();
            Console.Write("Press Enter to return to the menu...");
            Console.ReadLine();
        }
    }
}
