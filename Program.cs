using System;

namespace AccountProgram
{
    //enum for menu option to be displayed for the user
    enum MenuOption
    {
        Withdrawn = 1,
        Deposit,
        Print,
        Transfer,
        AddAccount,
        PrintTransactionHistory,
        Quit
    }
    //creating a Bank Class to contain all the accounts in it
    class Bank
    {
        List<Account> _accounts = new List<Account>();          //A List to store all the accounts in the bank
        List<Transaction> _transactions = new List<Transaction>();     //A List to store all the transaction of the bank

        public List<Transaction> Transactions
        {
            get => _transactions;
            set => _transactions = value;
        }
        public Bank() { }
        public void AddAccount(Account account)                 //A void to add a new account
        {
            _accounts.Add(account);
        }
        public Account GetAccount(String name)                  //A Account Method to return a account
        {
            for (int i = 0; i < _accounts.Count; i++)
            {
                if (_accounts[i].name == name)
                {
                    return _accounts[i];
                }
            }
            return null;

        }

        //To execute a particular transaction
        public void ExecuteTransaction(Transaction transaction)
        {
            transaction.Execute();
            if (transaction.Success)
                _transactions.Add(transaction);
        }
        //To Rollback a particular transaction
        public void RollbackTransaction(Transaction transaction)
        {
            transaction.Rollback();
            if (transaction.Reversed)
                _transactions.Remove(transaction);
        }

        //printing the transaction History
        public void PrintTransactionHistory()
        {
            Console.WriteLine("   |   Date      Time" + new String(' ', 2) + "|  Transaction   |          Information");
            for (int i = 0; i < _transactions.Count; i++)
            {
                try
                {
                    Console.Write("#" + (i + 1) + " |");
                    _transactions[i].Print();
                }
                catch (NullReferenceException)
                {
                    continue;
                }
            }
        }
    }

    abstract public class Transaction                   //A Abstract class named Transaction for different transaction methods
    {
        //instance variables for sub classes
        protected decimal _amount;
        protected bool _success;
        private bool _executed;
        private bool _reversed;
        private DateTime _dateStamp;
        //mutators and accessors for different variables
        public bool Success
        {
            get => _success;
            set => _success = value;
        }
        public bool Executed
        {
            get => _executed;
            set => _executed = value;
        }
        public bool Reversed
        {
            get => _reversed;
            set => _reversed = value;
        }
        public DateTime DateStamp
        {
            get => _dateStamp;
            set => _dateStamp = value;

        }
        public Transaction(decimal amount)
        {
            this._amount = amount;
        }

        //abstract & virtual voids
        public abstract void Print();
        public virtual void Execute()
        {
            if (_success && _executed)
            {
                throw new InvalidOperationException("The Transaction has already been executed sucessfully");
            }
            Console.WriteLine("Transaction in Progress...");
            DateStamp = DateTime.Now;
        }
        public virtual void Rollback()
        {
            if (_reversed)
            {
                throw new InvalidOperationException("The Transaction has already Rolled back");
            }
            else
            {
                Console.WriteLine("Rollback in Progress...");
                DateStamp = DateTime.Now;
            }
        }

    }

    //class of Withdraw Transaction (subclass of Transaction)
    class WithdrawTransaction : Transaction
    {
        //creating all the instance variables
        private Account _account;
        //constructor of withdraw class(base Transaction)
        public WithdrawTransaction(Account account, decimal amount) : base(amount)
        {
            this._account = account;
            this._amount = amount;
        }

        //printing the status of withdrawing amount (override void)
        public override void Print()
        {
            if (Reversed)
            {
                Console.WriteLine("Money Withdrawn Rollbacked \nAccount Name: {0}\nAmount: {1:C} \nDate Time: {2}", _account.name, _amount, DateStamp);
            }
            else if (_success)
            {
                Console.WriteLine(DateStamp + "| Money Withdraw | Amount: {0:C} From: {1}'s Account", _amount, _account.name);
            }
            else if (!_success)
            {
                Console.WriteLine("Money Withdrawn UnSuccessful \nAccount Name: {0}\nAmount: {1:C} \nDate Time: {2}", _account.name, _amount, DateStamp);
            }
        }
        //Executing the withdraw process
        public override void Execute()
        {

            base.Execute();

            if (!Executed)
            {
                if (_account.Balance < _amount)
                {
                    throw new InvalidOperationException("You have Insufficient Balance");
                }
                _success = _account.Withdrawn(_amount);
                base.Executed = true;
            }
        }
        //Rollback the withdrawn money
        public override void Rollback()
        {
            base.Rollback();

            //Rollback only if the withdrawn is success and it is not reversed already
            _account.Balance += _amount;
            Reversed = true;
        }
    }

    //creating a Deposit Class (subclass of Transaction)
    class DepositTransaction : Transaction
    {
        Account _account;

        public DepositTransaction(Account account, decimal amount) : base(amount)
        {
            this._account = account;
            this._amount = amount;
        }

        public override void Execute()
        {
            base.Execute();
            if (_amount > 200000)
            {
                throw new InvalidOperationException("You can't Deposit large amount of money in your Account");         //if deposit is more than 200000 then it will throw error
            }
            _success = _account.Deposit(_amount);
            base.Executed = true;
        }

        public override void Rollback()
        {
            base.Rollback();
            //Rollback only if the deposit is success and it is not reversed already
            if (_success && !Reversed)
            {
                _account.Balance -= _amount;
                Reversed = true;
            }
            else if (!_success)
            {
                throw new InvalidOperationException("Your Transaction has not completed!");
            }
        }
        //printing the status of the deposit class

        public override void Print()
        {
            if (Reversed)
            {
                Console.WriteLine("Money deposit Rollbacked \nAccount Name: {0}\nAmount: {1:C} \nDate Time: {2}", _account.name, _amount, DateStamp);
            }
            else if (_success)
            {
                Console.WriteLine(DateStamp + "| Money Deposit  | Amount: {0:C} From: {1}'s Account", _amount, _account.name);
            }
            else if (!_success)
            {
                Console.WriteLine("Money Deposite UnSuccessful \nAccount Name: {0}\nAmount: {1:C} \nDate Time: {2}", _account.name, _amount, DateStamp);
            }
        }
    }

    //creating the class of Transfer Transaction (subclass of Transaction)

    class TransferTransaction : Transaction
    {
        Account _fromAccount;
        Account _toAccount;
        DepositTransaction _deposit;
        WithdrawTransaction _withdraw;

        //constructor of Transfer Transaction
        public TransferTransaction(Account fromAccount, Account toAccount, decimal amount) : base(amount)
        {
            this._fromAccount = fromAccount;
            this._toAccount = toAccount;
            this._amount = amount;
            this._deposit = new DepositTransaction(toAccount, amount);
            this._withdraw = new WithdrawTransaction(fromAccount, amount);
        }

        //Executing the transfer
        public override void Execute()
        {
            base.Execute();
            if (_fromAccount == _toAccount)
            {
                Console.Write("Do you really want to transfer Money in your Own Account: ");
                string verify = Console.ReadLine();
                if (verify == "no")
                {
                    return;
                }
            }

            if (!Executed)
            {
                try
                {
                    _withdraw.Execute();            //executing only if withdrawn was successful
                    if (_withdraw.Success)
                    {
                        _deposit.Execute();
                        Executed = true;
                        Success = true;
                    }
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine(exception.Message);       //catching the error from previous error
                }
            }

            if (!_deposit.Success && _withdraw.Success)
            {
                _withdraw.Rollback();
                Console.WriteLine("Money has been Rollback to Sender's Account");
                _deposit.Print();
            }
        }

        public override void Rollback()
        {
            base.Rollback();
            //rollback the transfer only if it is not reveresed and the transfer was successful
            if (!Reversed || _success)
            {
                _withdraw.Rollback();
                if (_withdraw.Reversed)
                {
                    _deposit.Rollback();
                    Reversed = true;
                }
            }
        }

        //printing the status of the transfer transaction
        public override void Print()
        {
            if (Reversed)
            {
                Console.WriteLine("Transfer Transaction has been Rollbacked");
                Console.WriteLine("Reciever: {0}", _fromAccount.name);
                Console.WriteLine("Sender: {0}", _toAccount.name);
                Console.WriteLine("Amount: {0}", _amount);
            }
            else if (!_success)
            {
                Console.WriteLine("Transfer Transaction has been UnSuccessful");
                Console.WriteLine("Reciever: {0}", _fromAccount.name);
                Console.WriteLine("Sender: {0}", _toAccount.name);
                Console.WriteLine("Amount: {0}", _amount);
            }
            else if (_success)
            {
                Console.WriteLine(DateStamp + "| Money Transfer | Amount: {0:C} From: {1}'s Account To: {2}'s Account", _amount, _fromAccount.name, _toAccount.name);
            }
        }
    }

    class Account
    {
        //creating instance variables
        private decimal _balance;
        private string _name;
        //creating constructor
        public Account(string name, decimal balance)
        {
            _balance = balance;
            if (name.Length > 10)
                _name = name.Substring(0, 10);
            else
                _name = name;
        }
        //creating a method to add money to balance
        public bool Deposit(decimal amount)
        {
            if (amount > 0)
            {
                _balance += amount;
                Console.WriteLine("Money has been deposited Successfully");
                Console.WriteLine("Current balance: {0:C}", _balance);
                return true;
            }
            else
            {
                Console.WriteLine("Payment Failed!");
                Console.WriteLine("You can't deposte {0:C}, You can only deposit more than ₹0", amount);
                return false;
            }
        }

        //creating a method to withdraw money from balance
        public bool Withdrawn(decimal amount)
        {
            if (amount > 0 && amount < _balance)
            {
                _balance -= amount;
                Console.WriteLine("Current balance: {0:C}", _balance);
                Console.WriteLine("Money has been Withdrawn Successfully");
                return true;
            }
            else if (amount > _balance)
            {
                Console.WriteLine("Payment Failed!");
                Console.WriteLine("You don't have {0:C} in your account", amount);
                return false;
            }
            else
            {
                Console.WriteLine("Payment Failed!");
                Console.WriteLine("You can't withdraw {0:C}, You can only withdraw more than ₹0", amount);
                return false;
            }
        }

        //printing the user name and balance
        public void Print()
        {
            Console.WriteLine("name: {0}\nbalance: {1:C}", _name, _balance);
        }

        //a get function to return name
        public string name
        {
            get
            {
                return _name;
            }
        }

        public decimal Balance
        {
            get
            {
                return _balance;
            }
            set
            {
                _balance = value;
            }
        }


        class BankSystem
        {
            //function to display the menu and input the option
            static MenuOption ReadUserOption()
            {
                Console.WriteLine("|" + new string('-', 30) + "|");
                Console.WriteLine("|" + "    How can we Help you?" + new string(' ', 6) + "|");
                Console.WriteLine("|" + new string('-', 30) + "|");
                Console.WriteLine("|" + "1. Withdraw Money" + new string(' ', 13) + "|");
                Console.WriteLine("|" + "2. Deposit Money" + new string(' ', 14) + "|");
                Console.WriteLine("|" + "3. Get info" + new string(' ', 19) + "|");
                Console.WriteLine("|" + "4. Transfer Money" + new string(' ', 13) + "|");
                Console.WriteLine("|" + "5. Add new Account" + new string(' ', 12) + "|");
                Console.WriteLine("|" + "6. Print Transaction History" + new string(' ', 2) + "|");
                Console.WriteLine("|" + "7. Exit Bank" + new string(' ', 18) + "|");
                Console.WriteLine("|" + new string('-', 30) + "|");
                int option = 0;
                do
                {
                    Console.Write("Enter Your action: ");
                    option = Convert.ToInt32(Console.ReadLine());
                    if (option > 7 || option < 1)
                    {
                        Console.WriteLine("Please enter a valid Command");
                    }
                    MenuOption option_ = (MenuOption)(option);
                    return option_;
                } while (option < 1 || option > 7);                 //condition applied so that option can only be from 1 to 4
            }

            //function to add money to account
            static void DoDeposit(Account account, Bank bank)
            {
                try
                {
                    Console.Write("Enter the amount You want to deposit: ");
                    decimal amount = Convert.ToDecimal(Console.ReadLine());
                    DepositTransaction deposit = new DepositTransaction(account, amount);
                    bank.ExecuteTransaction(deposit);
                    if (deposit.Success)
                    {
                        Console.Write("Do you want to Rollback: ");         //Asking if the user wants to Rollback the transaction
                        string Ask = Console.ReadLine();
                        if (Ask.ToLower() == "yes")
                        {
                            bank.RollbackTransaction(deposit);
                            Console.WriteLine("Your Transaction has been Rollback!");
                        }
                    }
                    else
                        deposit.Print();
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }

            //function to withdraw money from account
            static void DoWithdraw(Account account, Bank bank)
            {
                try
                {
                    Console.Write("Enter the amount You want to withdraw: ");
                    decimal amount = Convert.ToDecimal(Console.ReadLine());
                    WithdrawTransaction withdraw = new WithdrawTransaction(account, amount);
                    bank.ExecuteTransaction(withdraw);
                    if (withdraw.Success)
                    {
                        Console.Write("Do you want to Rollback: ");
                        string Ask = Console.ReadLine();
                        if (Ask.ToLower() == "yes")
                        {
                            bank.RollbackTransaction(withdraw);
                            Console.WriteLine("Your Transaction has been Rollback!");
                        }
                    }
                    else
                        withdraw.Print();
                }
                catch (InvalidOperationException exception)
                {
                    Console.WriteLine(exception.Message);
                }
            }

            static void DoTransfer(Account fromAccount, Account toAccount, Bank bank)
            {
                Console.Write("Enter the amount you want to transfer: ");
                int amount = Convert.ToInt32(Console.ReadLine());
                TransferTransaction transfer = new TransferTransaction(fromAccount, toAccount, amount);
                bank.ExecuteTransaction(transfer);
                if (transfer.Success)
                {
                    Console.WriteLine("Transaction Successfull!");
                    Console.Write("Do you want to Rollback: ");
                    string Ask = Console.ReadLine();
                    if (Ask.ToLower() == "yes")
                    {
                        bank.RollbackTransaction(transfer);
                        Console.WriteLine("Your Transaction has been Rollback!");
                    }
                }
                else
                {
                    transfer.Print();
                }
            }
            static void DoRollback(Bank bank)
            {
                Console.Write("Enter the Index of the Transaction you want to Rollback: ");
                int index = Convert.ToInt32(Console.ReadLine()) - 1;
                bank.RollbackTransaction(bank.Transactions[index]);
                Console.WriteLine("Transaction has been Rollbacked Successfully!");
            }

            //method to display the information of the account
            static void Print(Account account)
            {
                account.Print();
            }

            //method find a Account
            static Account FindAccount(Bank bank)
            {
                Console.Write("Enter the name of the Account: ");
                string name = Console.ReadLine();
                Account account = bank.GetAccount(name);
                return account;
            }

            public static void Main(string[] args)
            {
                Console.WriteLine(new string('-', 8) + " Welcome To Bank " + new string('-', 8));

                //creating a new object of bank
                Bank bank = new Bank();

                Account account;
                MenuOption option = MenuOption.AddAccount;
                //do..while to ask the user option until quit option has been inputted by the user
                do
                {
                    try
                    {
                        option = ReadUserOption();
                        switch (option)
                        {
                            case MenuOption.Withdrawn:
                                {
                                    account = FindAccount(bank);
                                    DoWithdraw(account, bank);
                                    break;
                                }
                            case MenuOption.Deposit:
                                {
                                    account = FindAccount(bank);
                                    DoDeposit(account, bank);
                                    break;
                                }
                            case MenuOption.Print:
                                {
                                    account = FindAccount(bank);
                                    Console.WriteLine(new string('-', 30));
                                    Print(account);
                                    Console.WriteLine(new string('-', 30));
                                    break;
                                }
                            case MenuOption.Transfer:
                                {
                                    Console.WriteLine("***    Sender's Account  ***");
                                    Account fromAccount = FindAccount(bank);
                                    Console.WriteLine("***    Reciever's Account  ***");
                                    Account toAccount = FindAccount(bank);
                                    DoTransfer(fromAccount, toAccount, bank);
                                    break;
                                }
                            case MenuOption.AddAccount:
                                {
                                    Console.Write("Enter the name of the new Account: ");
                                    string A_name = Console.ReadLine();
                                    Console.Write("Enter the starting balance of the Account: ");
                                    decimal A_balance = Convert.ToDecimal(Console.ReadLine());
                                    bank.AddAccount(new Account(A_name, A_balance));
                                    break;
                                }
                            case MenuOption.PrintTransactionHistory:
                                {
                                    bank.PrintTransactionHistory();
                                    Console.Write("Do you Want to Rollback a Transaction: ");
                                    string Ask = Console.ReadLine();
                                    if (Ask.ToLower() == "yes")
                                    {
                                        DoRollback(bank);
                                    }
                                    break;
                                }
                            case MenuOption.Quit:
                                {
                                    Console.WriteLine("----  Thanks for Visiting the Bank ----");
                                    break;
                                }
                        }
                    }
                    catch (NullReferenceException)          //if the account not found it will deliver this message
                    {
                        Console.WriteLine("No Account Found with this Name!");
                        continue;
                    }
                    catch (SystemException ex)              //catching all the other Errors
                    {
                        Console.WriteLine(ex.Message);
                        continue;
                    }
                } while (option != MenuOption.Quit);
            }


        }
    }
}