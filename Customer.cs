using System;
using System.Collections.Generic;
using System.Security.Principal;

namespace bankapp;

public class Customer
{
    private string customerNumber;
    private string name;
    private string contactDetails;
    private bool isBankStaff;
    private List<Account> accounts;

    public string CustomerNumber
    {
        get { return customerNumber; }
    }

    public string Name
    {
        get { return name; }
    }

    public string ContactDetails
    {
        get { return contactDetails; }
    }

    public bool IsBankStaff
    {
        get { return isBankStaff; }
    }

    public List<Account> Accounts
    {
        get { return accounts; }
    }

    public Customer(
        string customerNumber,
        string name,
        string contactDetails,
        bool isBankStaff)
    {
        if (string.IsNullOrWhiteSpace(customerNumber))
        {
            throw new ArgumentException(
                "Customer number is required."
            );
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Customer name is required."
            );
        }

        if (string.IsNullOrWhiteSpace(contactDetails))
        {
            throw new ArgumentException(
                "Contact details are required."
            );
        }

        this.customerNumber = customerNumber;
        this.name = name;
        this.contactDetails = contactDetails;
        this.isBankStaff = isBankStaff;

        accounts = new List<Account>();

        AddAccount(
            new EverydayAccount(
                customerNumber + "-E",
                1000m,
                this
            )
        );

        AddAccount(
            new InvestmentAccount(
                customerNumber + "-I",
                2500m,
                0.04m,
                10m,
                this
            )
        );

        AddAccount(
            new OmniAccount(
                customerNumber + "-O",
                1600m,
                0.03m,
                1000m,
                500m,
                15m,
        this
        )
        );
    }

    public void AddAccount(Account account)
    {
        accounts.Add(account);
    }

    public decimal AdjustFee(decimal fee)
    {
        if (isBankStaff)
        {
            return fee * 0.50m;
        }

        return fee;
    }
}