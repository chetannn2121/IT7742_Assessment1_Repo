namespace bankapp;

public class InvestmentAccount : Account
{
    private decimal interestRate;
    private decimal failedFee;

    public InvestmentAccount(
        string accountNumber,
        decimal openingBalance,
        decimal interestRate,
        decimal failedFee,
        Customer owner)
        : base(accountNumber, openingBalance, owner)
    {
        this.interestRate = interestRate;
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

        if (amount <= balance)
        {
            balance = balance - amount;

            lastTransactionStatus =
                "Withdrawal successful.";

            return lastTransactionStatus;
        }

        decimal fee =
            owner.AdjustFee(failedFee);

        if (balance >= fee)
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
        if (balance <= 0)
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