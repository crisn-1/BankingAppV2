using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;



namespace SimpleBankConsole
{
    internal class Program
    {
        //topup amount
        const double newAmount500 = 500;
        const double newAmount1500 = 1500;
        const double newAmount2000 = 2000;

        static void Main(string[] args)
        {
            //so i can use the peso sign
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            //bank system object does authentication and user registration, saves it into json
            BankSystem bank = new BankSystem();
            //always put variable u plan on using throughout a program, outside of a loop so it doesnt get overidden.
            Account account = new Account();

            //check if user has an already existing account
            SystemLoopStarter(account, bank);
        }

        static void SystemLoopStarter(Account account, BankSystem bank)
        {
            UserLogin(bank);

            bool isRunning = true;
            while (isRunning)
            {
                string input = actions(account, bank);

                switch (input)
                {
                    case "1":
                        CreateAccountUI(account, bank);
                        break;
                    case "2":
                        DepositTransactionUI(account);
                        break;
                    case "3":
                        WithdrawTransactionUI(account);
                        break;
                    case "4":
                        WriteAccountBalance(account.CheckBalance());
                        break;
                    case "5":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("You entered an invalid input.");
                        break;
                }
            }
                
        }
        //UI for actions user can do
        static string actions(Account account, BankSystem bank)
        {
            
            Console.WriteLine("\n --Welcome to Console Bank!--");
            Console.WriteLine("Please select an action.");
            Console.WriteLine("1.Create a new account.");
            Console.WriteLine("2.Deposit funds.");
            Console.WriteLine("3.Withdraw funds.");
            Console.WriteLine("4.Check account Balance.");
            Console.WriteLine("5.Exit.\n");
         
            string input = Console.ReadLine();

            return input;

        }

        static void WriteAccountBalance(double balance)
        {
            Console.WriteLine($"Your current account balance right now is: ₱{balance}");
        }

        //UI for selecting a topup amount
        static double SelectAmount()
        {
            double amount = 0;
            Console.WriteLine("1. ₱500");
            Console.WriteLine("2. ₱1,500");
            Console.WriteLine("3. ₱2,000");
            string input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    amount = newAmount500;
                    break;
                case "2":
                    amount = newAmount1500;
                    break;
                case "3":
                    amount = newAmount2000;
                    break;
                default:
                    Console.WriteLine("Invalid Number Input.");
                    break;
            }

            return amount;
        }
        //UI for creating an account 
        static void CreateAccountUI(Account account, BankSystem bank)
        {
            double startingBalance;
            string firstName;
            string lastName;
            string password;
            string retypedPassword;
            string username;

            Console.WriteLine("Please enter your first name: ");
            firstName = Console.ReadLine();
            Console.WriteLine("Please enter your last name: ");
            lastName = Console.ReadLine();
            Console.WriteLine("Please enter a username: ");
            username = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("Please enter a password: ");
                password = Console.ReadLine();
                Console.WriteLine("Please enter your password again: ");
                retypedPassword = Console.ReadLine();

                if (password != retypedPassword)
                {
                    Console.WriteLine("Password incorrect, enter your password again.");
                    continue;
                }
                //when user passes check, encrypt password
                password = Helper.HashPassword(retypedPassword);
                break;
            }

            while (true)
            {
                Console.WriteLine("Please enter a starting balance for your account");

                if (!double.TryParse(Console.ReadLine(), out startingBalance))
                {
                    Console.WriteLine("Invalid number try again!");
                    continue;

                }

                string fullName = firstName + " " + lastName;
                bool created = account.CreateAccount(fullName, startingBalance, username, password);

                if (!created)
                {
                    Console.WriteLine("Starting Balance must be at least a ₱100. \n");
                    continue;
                }

                //add new user to the account list
                bank.RegisterAccount(account);

                Console.WriteLine($"Greetings, {fullName}! Your account has been succesfully created ");
                Console.WriteLine($"Starting balance: ₱{startingBalance}");

                bool isLoggedIn = UserLogin(bank);

                if (isLoggedIn)
                {
                    SystemLoopStarter(account, bank);
                }
                else
                {
                    Console.WriteLine("\nPlease Log in first to access the Console Bank!");
                    UserLogin(bank);

                }

                break;
            }
        }

        static bool UserLogin(BankSystem bank)
        {
            while (true)
            {
                Console.WriteLine("\n--Welcome to Console Bank--\n");
                Console.WriteLine("Please enter your username: ");
                string username = Console.ReadLine();
                Console.WriteLine("Please enter your password: ");
                string password = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    Console.WriteLine("Please enter your username and password: ");
                    continue;
                }

                //if user passes null check save user account
                Account userAccount = bank.Login(username, password);

                if (userAccount != null) {
                    Console.WriteLine($"\n--Welcome back, {userAccount.Username}");
                }
                else
                {
                    Console.WriteLine("Please enter a correct username and password: ");
                    UserLogin(bank);
                }
            }
            
        }

        static void DepositTransactionUI(Account account)
        {
            double depositAmount;
            Console.WriteLine("Please select an amount to deposit.");

            depositAmount = SelectAmount();

            if (!account.DepositFunds(depositAmount))
            {
                Console.WriteLine("Woops! looks like you're going to exceed your account's maximum cap...\n");
                Console.WriteLine("You can either apply for an upgrade or withdraw some funds first...");
            }
            else
            {
                Console.WriteLine($"Thank you! You have succesfully deposited ₱{depositAmount} to your account!");
                WriteAccountBalance(account.Balance);

            }
        }

        static void WithdrawTransactionUI(Account account)
        {
            double withdrawAmount;
            Console.WriteLine("Please select an amount to withdraw.");

            withdrawAmount = SelectAmount();

            if (!account.WithdrawFunds(withdrawAmount))
            {
                Console.WriteLine("There was an issue withdrawing from your account! Check if your account has enough funds before withdrawing!");

            }
            else
            {
                Console.WriteLine($"Thank you! You have succesfully withdrawn ₱{withdrawAmount} from your account!");
                WriteAccountBalance(account.Balance);
            }

        }
    }
}
