using System.Globalization;

namespace bankapp;

// A general account cannot be created directly.
public abstract class Account
{
    protected string accountNumber;
    protected decimal balance;
    protected string lastTransactionStatus;
    protected Customer owner;

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public decimal Balance
    {
        get { return balance; }
    }

    public string LastTransactionStatus
    {
        get { return lastTransactionStatus; }
    }

    protected Account(
        string accountNumber,
        decimal openingBalance,
        Customer owner)
    {
        this.accountNumber = accountNumber;
        balance = openingBalance;
        this.owner = owner;

        lastTransactionStatus =
            "No transaction yet.";
    }

    public abstract string Deposit(decimal amount);

    public abstract string Withdraw(decimal amount);

    public abstract decimal CalculateInterest();

    protected string Money(decimal amount)
    {
        return amount.ToString(
            "C",
            CultureInfo.GetCultureInfo("en-NZ")
        );
    }

    public string GetAccountInfo()
    {
        return ToString() +
               " | " +
               accountNumber +
               " | Balance: " +
               Money(balance) +
               " | " +
               lastTransactionStatus;
    }

    public override string ToString()
    {
        return GetType().Name.Replace(
            "Account",
            ""
        );
    }
}