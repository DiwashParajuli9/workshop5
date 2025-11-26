using System;

class Program
{
    static void Main(string[] args)
    {
        // Create a new bank account
        BankAccount acc1 = new BankAccount("ACC123", 1000);

        // Show initial balance
        Console.WriteLine("Account Number: " + acc1.AccountNumber);
        Console.WriteLine("Initial Balance: " + acc1.Balance);

        // Deposit
        acc1.Deposit(500);
        Console.WriteLine("After Deposit: " + acc1.Balance);

        // Withdraw
        acc1.Withdraw(300);
        Console.WriteLine("After Withdraw: " + acc1.Balance);
    }
}