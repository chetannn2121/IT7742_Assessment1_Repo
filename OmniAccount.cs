namespace bankapp;

public class OmniAccount : Account
{
    private decimal interestRate;
    private decimal threshold;
    private decimal overdraftLimit;
    private decimal failedFee;

    public OmniAccount(
        string accountNumber,
        decimal openingBalance,
        decimal interestRate,
        decimal threshold,
        decimal overdraftLimit,
        decimal failedFee,
        Customer owner)
        : base(accountNumber, openingBalance, owner)
    {
        this.interestRate = interestRate;
        this.threshold = threshold;
        this.overdraftLimit = overdraftLimit;
        this.failedFee = failedFee;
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

            return lastTransactionStatus;
        }

        if (balance - amount >= -overdraftLimit)
        {
            balance = balance - amount;

            lastTransactionStatus =
                "Withdrawal successful.";

            return lastTransactionStatus;
        }

        decimal fee =
            owner.AdjustFee(failedFee);

        if (balance - fee >= -overdraftLimit)
        {
            balance = balance - fee;

            lastTransactionStatus =
                "Withdrawal failed. Fee charged: " +
                Money(fee);
        }
        else
        {
            lastTransactionStatus =
                "Withdrawal failed. No fee charged.";
        }

        return lastTransactionStatus;
    }

    public override decimal CalculateInterest()
    {
        if (balance <= threshold)
        {
            lastTransactionStatus =
                "No interest available.";

            return 0m;
        }

        decimal interest =
            balance * interestRate;

        balance = balance + interest;

        lastTransactionStatus =
            "Interest added: " +
            Money(interest);

        return interest;
    }
}