// BankAccount.cs
public class BankAccount
{
    // private fields
    private string accountNumber;
    private double balance;

    // public property: AccountNumber (read-only)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // public property: Balance (public get, private set) with validation
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value < 0)
            {
                throw new ArgumentException("Balance cannot be negative.");
            }
            balance = value;
        }
    }

    // constructor: pass account number and initial balance
    public BankAccount(string accNo, double initialBalance)
    {
        if (string.IsNullOrWhiteSpace(accNo))
        {
            throw new ArgumentException("Account number cannot be empty.");
        }

        accountNumber = accNo;
        Balance = initialBalance;  // use property to apply validation
    }

    // Deposit
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be greater than zero.");
        }

        Balance += amount;
    }

    // Withdraw
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than zero.");
        }

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient balance.");
        }

        Balance -= amount;
    }
}