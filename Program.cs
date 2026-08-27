using System;
using System.Globalization;

namespace bankapp;

internal class Program
{
    static void Main()
    {
        CultureInfo.DefaultThreadCurrentCulture =
            CultureInfo.GetCultureInfo("en-NZ");

        Console.WriteLine("BANK APP");
        Console.WriteLine("--------");

        Customer customer = ChooseCustomer();

        // The Account variable can hold any account type.
        Account selectedAccount =
            ChooseAccount(customer);

        bool running = true;

        while (running)
        {
            Console.WriteLine();
            Console.WriteLine(
                "Customer: " + customer.Name
            );

            Console.WriteLine(
                "Account: " + selectedAccount
            );

            Console.WriteLine(
                "Balance: " +
                selectedAccount.Balance.ToString("C")
            );

            Console.WriteLine();
            Console.WriteLine("D - Deposit");
            Console.WriteLine("W - Withdraw");
            Console.WriteLine("I - Add interest");
            Console.WriteLine("A - Change account");
            Console.WriteLine("C - Change customer");
            Console.WriteLine("Q - Quit");
            Console.Write("Enter choice: ");

            string choice =
                (Console.ReadLine() ?? "")
                .ToUpperInvariant();

            if (choice == "D")
            {
                Console.Write("Enter deposit: ");

                if (decimal.TryParse(
                        Console.ReadLine(),
                        out decimal amount))
                {
                    Console.WriteLine(
                        selectedAccount.Deposit(amount)
                    );

                    Console.WriteLine(
                        selectedAccount.GetAccountInfo()
                    );
                }
                else
                {
                    Console.WriteLine(
                        "Amount is not valid."
                    );
                }
            }
            else if (choice == "W")
            {
                Console.Write("Enter withdrawal: ");

                if (decimal.TryParse(
                        Console.ReadLine(),
                        out decimal amount))
                {
                    Console.WriteLine(
                        selectedAccount.Withdraw(amount)
                    );

                    Console.WriteLine(
                        selectedAccount.GetAccountInfo()
                    );
                }
                else
                {
                    Console.WriteLine(
                        "Amount is not valid."
                    );
                }
            }
            else if (choice == "I")
            {
                selectedAccount.CalculateInterest();

                Console.WriteLine(
                    selectedAccount
                        .LastTransactionStatus
                );

                Console.WriteLine(
                    selectedAccount.GetAccountInfo()
                );
            }
            else if (choice == "A")
            {
                selectedAccount =
                    ChooseAccount(customer);
            }
            else if (choice == "C")
            {
                customer = ChooseCustomer();

                selectedAccount =
                    ChooseAccount(customer);
            }
            else if (choice == "Q")
            {
                running = false;
            }
            else
            {
                Console.WriteLine(
                    "Choice is not valid."
                );
            }
        }

        Console.WriteLine();
        Console.WriteLine("Bank App closed.");
    }

    static Customer ChooseCustomer()
    {
        Console.WriteLine();
        Console.Write(
            "Are you bank staff? Y or N: "
        );

        string answer =
            (Console.ReadLine() ?? "")
            .ToUpperInvariant();

        if (answer == "Y")
        {
            return new Customer(
                "S003",
                "Bank Staff",
                "bankstaff@gmail.com",
                true
            );
        }

        return new Customer(
            "C003",
            "Customer",
            "customer@gmail.com",
            false
        );
    }

    static Account ChooseAccount(
        Customer customer)
    {
        Console.WriteLine();
        Console.WriteLine("E - Everyday Account");
        Console.WriteLine("I - Investment Account");
        Console.WriteLine("O - Omni Account");
        Console.Write("Select account: ");

        string answer =
            (Console.ReadLine() ?? "")
            .ToUpperInvariant();

        if (answer == "I")
        {
            return customer.Accounts[1];
        }

        if (answer == "O")
        {
            return customer.Accounts[2];
        }

        return customer.Accounts[0];
    }
}