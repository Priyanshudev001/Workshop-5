public class BankAccount
{
    private string accountNumber;
    private double balance;

    // Constructor to set account number and initial balance
    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;

        if (initialBalance <= 0)
        {
            throw new Exception("Initial balance must be greater than 0.");
        }

        this.balance = initialBalance;
    }

    // AccountNumber property (GET only)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance property (GET only, SET private)
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                throw new Exception("Balance cannot be zero or negative.");
            }
            balance = value;
        }
    }

    // Deposit Method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
            return;
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Withdraw Method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than 0.");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance!");
            return;
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}
