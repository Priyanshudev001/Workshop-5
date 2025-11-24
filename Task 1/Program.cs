class Program
{
    static void Main(string[] args)
    {
        BankAccount acc = new BankAccount("AC12345", 5000);

        Console.WriteLine("Account Number: " + acc.AccountNumber);
        Console.WriteLine("Initial Balance: " + acc.Balance);

        acc.Deposit(1500);
        acc.Withdraw(2000);

        Console.WriteLine("Remaining Balance: " + acc.Balance);
    }
}
