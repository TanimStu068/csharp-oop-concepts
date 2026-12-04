using System;

class Account
{
    public string AccountHolder { get; set; }
    private double Balance;
    protected string AccountType = "savings";
    internal int AccountNumber { get; set; }

    public Account(string holder, double balance, int number)
    {
        AccountHolder = holder;
        Balance = balance;
        AccountNumber = number;
    }

    public void Deposit(double amount)
    {
        Balance += amount;
        Console.WriteLine($"{amount} deposited. New balance = {Balance}");
    }

    //public method to display info
    public void DisplayInfo()
    {
        Console.WriteLine($"Holder: {AccountHolder}, Account #: {AccountNumber}");
        Console.WriteLine($"Account Type: {AccountType}");
        Console.WriteLine($"Balance: {Balance}");
    }
}

class PremiumAccount : Account
{
    public PremiumAccount(string holder, double balance, int number) : base(holder, balance, number) { }

    public void ShowAccountType()
    {
        Console.WriteLine($"Premium Account Type: {AccountType}");
    }
}

class Program
{
    static void Main()
    {
        Account acc1 = new Account("Alice", 1000, 12345);

        acc1.Deposit(500);
        acc1.DisplayInfo();

        Console.WriteLine($"Account Holder: {acc1.AccountHolder}");
        Console.WriteLine($"Account Number: {acc1.AccountNumber}");
    }
}