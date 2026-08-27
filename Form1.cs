using System;
using System.Globalization;
using System.Security.Principal;
using System.Windows.Forms;
using bankapp;

namespace bankGUI;

public partial class Form1 : Form
{
    private readonly Customer regularCustomer;
    private readonly Customer staffCustomer;

    private Customer currentCustomer;
    private Account currentAccount;

    public Form1()
    {
        InitializeComponent();

        regularCustomer = new Customer(
            "C003",
            "Customer",
            "customer@gmail.com",
            false
        );

        staffCustomer = new Customer(
            "S003",
            "Bank Staff",
            "bankstaff@gmail.com",
            true
        );

        currentCustomer = regularCustomer;
        currentAccount = regularCustomer.Accounts[0];

        accountComboBox.Items.Add(
            "Everyday Account"
        );

        accountComboBox.Items.Add(
            "Investment Account"
        );

        accountComboBox.Items.Add(
            "Omni Account"
        );

        accountComboBox.SelectedIndex = 0;

        ShowCustomer();
        ShowAccount();
    }

    private void BankStaffChanged(
        object sender,
        EventArgs e)
    {
        if (bankStaffCheckBox.Checked)
        {
            currentCustomer = staffCustomer;
        }
        else
        {
            currentCustomer = regularCustomer;
        }

        int position =
            accountComboBox.SelectedIndex;

        if (position < 0)
        {
            position = 0;
        }

        currentAccount =
            currentCustomer.Accounts[position];

        historyListBox.Items.Clear();

        statusValueLabel.Text =
            "Customer changed.";

        ShowCustomer();
        ShowAccount();
    }

    private void AccountChanged(
        object sender,
        EventArgs e)
    {
        int position =
            accountComboBox.SelectedIndex;

        if (position >= 0)
        {
            currentAccount =
                currentCustomer.Accounts[position];

            ShowAccount();
        }
    }

    private void DepositClicked(
        object sender,
        EventArgs e)
    {
        if (decimal.TryParse(
                amountTextBox.Text,
                out decimal amount))
        {
            string message =
                currentAccount.Deposit(amount);

            statusValueLabel.Text = message;

            historyListBox.Items.Insert(
                0,
                message
            );

            amountTextBox.Clear();
            ShowAccount();
        }
        else
        {
            statusValueLabel.Text =
                "Enter a valid amount.";
        }
    }

    private void WithdrawClicked(
        object sender,
        EventArgs e)
    {
        if (decimal.TryParse(
                amountTextBox.Text,
                out decimal amount))
        {
            string message =
                currentAccount.Withdraw(amount);

            statusValueLabel.Text = message;

            historyListBox.Items.Insert(
                0,
                message
            );

            amountTextBox.Clear();
            ShowAccount();
        }
        else
        {
            statusValueLabel.Text =
                "Enter a valid amount.";
        }
    }

    private void InterestClicked(
        object sender,
        EventArgs e)
    {
        currentAccount.CalculateInterest();

        string message =
            currentAccount.LastTransactionStatus;

        statusValueLabel.Text = message;

        historyListBox.Items.Insert(
            0,
            message
        );

        ShowAccount();
    }

    private void ShowCustomer()
    {
        customerNumberValueLabel.Text =
            currentCustomer.CustomerNumber;

        customerNameValueLabel.Text =
            currentCustomer.Name;

        contactValueLabel.Text =
            currentCustomer.ContactDetails;
    }

    private void ShowAccount()
    {
        accountNumberValueLabel.Text =
            currentAccount.AccountNumber;

        balanceValueLabel.Text =
            currentAccount.Balance.ToString(
                "C",
                CultureInfo.GetCultureInfo("en-NZ")
            );
    }
}