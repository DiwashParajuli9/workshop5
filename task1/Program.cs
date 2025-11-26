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
            // TODO: allow only positive values (> 0). If invalid, throw ArgumentException.
        }
    }

    // constructor: pass account number and initial balance
    public BankAccount(string accNo, double initialBalance)
    {
        // TODO: set accountNumber, and set Balance via property (so validation applies)
    }

    // Deposit
    public void Deposit(double amount)
    {
        // TODO: validate amount > 0, then increase balance
    }

    // Withdraw
    public void Withdraw(double amount)
    {
        // TODO: validate amount > 0 and amount <= balance, then decrease balance
    }
}