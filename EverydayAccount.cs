namespace bankapp;

public class EverydayAccount : Account
{
    public EverydayAccount(
        string accountNumber,
        decimal openingBalance,
        Customer owner)
        : base(accountNumber, openingBalance, owner)
    {
    }

    public override string Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            lastTransactionStatus =
                "Enter a valid deposit amount.";

            return lastTransactionStatus;
        }

        balance = balance + amount;

        lastTransactionStatus =
            "Deposit successful.";

        return lastTransactionStatus;
    }

    public override string Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            lastTransactionStatus =
                "Enter a valid withdrawal amount.";
        }
        else if (amount > balance)
        {
            lastTransactionStatus =
                "Not enough money.";
        }
        else
        {
            balance = balance - amount;

            lastTransactionStatus =
                "Withdrawal successful.";
        }

        return lastTransactionStatus;
    }

    public override decimal CalculateInterest()
    {
        lastTransactionStatus =
            "No interest available.";

        return 0m;
    }
}