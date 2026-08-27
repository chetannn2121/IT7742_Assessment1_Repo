using System.Drawing;
using System.Windows.Forms;

namespace bankGUI;

partial class Form1
{
    private System.ComponentModel.IContainer? components;

    private Panel sidePanel = null!;
    private PictureBox logoPictureBox = null!;
    private Panel yellowAccentPanel = null!;

    private Panel customerPanel = null!;
    private Label customerHeadingLabel = null!;
    private Label customerNumberTextLabel = null!;
    private Label customerNumberValueLabel = null!;
    private Label customerNameTextLabel = null!;
    private Label customerNameValueLabel = null!;
    private Label contactTextLabel = null!;
    private Label contactValueLabel = null!;
    private CheckBox bankStaffCheckBox = null!;

    private Panel accountPanel = null!;
    private Label accountHeadingLabel = null!;
    private Label accountTypeTextLabel = null!;
    private ComboBox accountComboBox = null!;
    private Label accountNumberTextLabel = null!;
    private Label accountNumberValueLabel = null!;
    private Label balanceTextLabel = null!;
    private Label balanceValueLabel = null!;

    private Panel transactionPanel = null!;
    private Label transactionHeadingLabel = null!;
    private Label amountTextLabel = null!;
    private TextBox amountTextBox = null!;
    private Button depositButton = null!;
    private Button withdrawButton = null!;
    private Button interestButton = null!;

    private Panel historyPanel = null!;
    private Label historyHeadingLabel = null!;
    private ListBox historyListBox = null!;
    private Label statusTextLabel = null!;
    private Label statusValueLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        sidePanel = new Panel();
        logoPictureBox = new PictureBox();
        yellowAccentPanel = new Panel();

        customerPanel = new Panel();
        customerHeadingLabel = new Label();
        customerNumberTextLabel = new Label();
        customerNumberValueLabel = new Label();
        customerNameTextLabel = new Label();
        customerNameValueLabel = new Label();
        contactTextLabel = new Label();
        contactValueLabel = new Label();
        bankStaffCheckBox = new CheckBox();

        accountPanel = new Panel();
        accountHeadingLabel = new Label();
        accountTypeTextLabel = new Label();
        accountComboBox = new ComboBox();
        accountNumberTextLabel = new Label();
        accountNumberValueLabel = new Label();
        balanceTextLabel = new Label();
        balanceValueLabel = new Label();

        transactionPanel = new Panel();
        transactionHeadingLabel = new Label();
        amountTextLabel = new Label();
        amountTextBox = new TextBox();
        depositButton = new Button();
        withdrawButton = new Button();
        interestButton = new Button();

        historyPanel = new Panel();
        historyHeadingLabel = new Label();
        historyListBox = new ListBox();
        statusTextLabel = new Label();
        statusValueLabel = new Label();

        sidePanel.SuspendLayout();
        customerPanel.SuspendLayout();
        accountPanel.SuspendLayout();
        transactionPanel.SuspendLayout();
        historyPanel.SuspendLayout();
        SuspendLayout();

        sidePanel.BackColor =
            Color.FromArgb(29, 122, 120);

        sidePanel.Controls.Add(
            logoPictureBox
        );

        sidePanel.Controls.Add(
            yellowAccentPanel
        );

        sidePanel.Location = new Point(0, 0);
        sidePanel.Name = "sidePanel";
        sidePanel.Size = new Size(150, 760);

        logoPictureBox.BackColor = Color.White;
        logoPictureBox.BorderStyle =
            BorderStyle.FixedSingle;

        logoPictureBox.Location =
            new Point(20, 25);

        logoPictureBox.Name =
            "logoPictureBox";

        logoPictureBox.Size =
            new Size(110, 90);

        logoPictureBox.SizeMode =
            PictureBoxSizeMode.Zoom;

        logoPictureBox.TabStop = false;

        yellowAccentPanel.BackColor =
            Color.FromArgb(242, 201, 76);

        yellowAccentPanel.Location =
            new Point(20, 130);

        yellowAccentPanel.Name =
            "yellowAccentPanel";

        yellowAccentPanel.Size =
            new Size(110, 6);

        customerPanel.BackColor = Color.White;
        customerPanel.BorderStyle =
            BorderStyle.FixedSingle;

        customerPanel.Controls.Add(
            customerHeadingLabel
        );

        customerPanel.Controls.Add(
            customerNumberTextLabel
        );

        customerPanel.Controls.Add(
            customerNumberValueLabel
        );

        customerPanel.Controls.Add(
            customerNameTextLabel
        );

        customerPanel.Controls.Add(
            customerNameValueLabel
        );

        customerPanel.Controls.Add(
            contactTextLabel
        );

        customerPanel.Controls.Add(
            contactValueLabel
        );

        customerPanel.Controls.Add(
            bankStaffCheckBox
        );

        customerPanel.Location =
            new Point(175, 20);

        customerPanel.Name =
            "customerPanel";

        customerPanel.Size =
            new Size(1000, 170);

        customerHeadingLabel.AutoSize = true;
        customerHeadingLabel.Font =
            new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold
            );

        customerHeadingLabel.ForeColor =
            Color.FromArgb(23, 63, 62);

        customerHeadingLabel.Location =
            new Point(25, 15);

        customerHeadingLabel.Name =
            "customerHeadingLabel";

        customerHeadingLabel.Text =
            "Customer";

        customerNumberTextLabel.AutoSize =
            true;

        customerNumberTextLabel.Location =
            new Point(25, 60);

        customerNumberTextLabel.Name =
            "customerNumberTextLabel";

        customerNumberTextLabel.Text =
            "Customer number";

        customerNumberValueLabel.BackColor =
            Color.White;

        customerNumberValueLabel.BorderStyle =
            BorderStyle.FixedSingle;

        customerNumberValueLabel.Location =
            new Point(25, 85);

        customerNumberValueLabel.Name =
            "customerNumberValueLabel";

        customerNumberValueLabel.Size =
            new Size(180, 38);

        customerNumberValueLabel.Text = "-";

        customerNumberValueLabel.TextAlign =
            ContentAlignment.MiddleLeft;

        customerNameTextLabel.AutoSize = true;

        customerNameTextLabel.Location =
            new Point(235, 60);

        customerNameTextLabel.Name =
            "customerNameTextLabel";

        customerNameTextLabel.Text = "Name";

        customerNameValueLabel.BorderStyle =
            BorderStyle.FixedSingle;

        customerNameValueLabel.Location =
            new Point(235, 85);

        customerNameValueLabel.Name =
            "customerNameValueLabel";

        customerNameValueLabel.Size =
            new Size(240, 38);

        customerNameValueLabel.Text = "-";

        customerNameValueLabel.TextAlign =
            ContentAlignment.MiddleLeft;

        contactTextLabel.AutoSize = true;

        contactTextLabel.Location =
            new Point(505, 60);

        contactTextLabel.Name =
            "contactTextLabel";

        contactTextLabel.Text = "Contact";

        contactValueLabel.BorderStyle =
            BorderStyle.FixedSingle;

        contactValueLabel.Location =
            new Point(505, 85);

        contactValueLabel.Name =
            "contactValueLabel";

        contactValueLabel.Size =
            new Size(280, 38);

        contactValueLabel.Text = "-";

        contactValueLabel.TextAlign =
            ContentAlignment.MiddleLeft;

        bankStaffCheckBox.AutoSize = true;

        bankStaffCheckBox.Location =
            new Point(830, 92);

        bankStaffCheckBox.Name =
            "bankStaffCheckBox";

        bankStaffCheckBox.Size =
            new Size(105, 27);

        bankStaffCheckBox.Text =
            "Bank Staff";

        bankStaffCheckBox.UseVisualStyleBackColor =
            true;

        bankStaffCheckBox.CheckedChanged +=
            BankStaffChanged;

        accountPanel.BackColor = Color.White;
        accountPanel.BorderStyle =
            BorderStyle.FixedSingle;

        accountPanel.Controls.Add(
            accountHeadingLabel
        );

        accountPanel.Controls.Add(
            accountTypeTextLabel
        );

        accountPanel.Controls.Add(
            accountComboBox
        );

        accountPanel.Controls.Add(
            accountNumberTextLabel
        );

        accountPanel.Controls.Add(
            accountNumberValueLabel
        );

        accountPanel.Controls.Add(
            balanceTextLabel
        );

        accountPanel.Controls.Add(
            balanceValueLabel
        );

        accountPanel.Location =
            new Point(175, 215);

        accountPanel.Name =
            "accountPanel";

        accountPanel.Size =
            new Size(420, 245);

        accountHeadingLabel.AutoSize = true;

        accountHeadingLabel.Font =
            new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold
            );

        accountHeadingLabel.ForeColor =
            Color.FromArgb(23, 63, 62);

        accountHeadingLabel.Location =
            new Point(25, 15);

        accountHeadingLabel.Name =
            "accountHeadingLabel";

        accountHeadingLabel.Text = "Account";

        accountTypeTextLabel.AutoSize = true;

        accountTypeTextLabel.Location =
            new Point(25, 55);

        accountTypeTextLabel.Name =
            "accountTypeTextLabel";

        accountTypeTextLabel.Text =
            "Account type";

        accountComboBox.BackColor =
            Color.FromArgb(232, 244, 243);

        accountComboBox.DropDownStyle =
            ComboBoxStyle.DropDownList;

        accountComboBox.Location =
            new Point(25, 82);

        accountComboBox.Name =
            "accountComboBox";

        accountComboBox.Size =
            new Size(365, 31);

        accountComboBox.SelectedIndexChanged +=
            AccountChanged;

        accountNumberTextLabel.AutoSize = true;

        accountNumberTextLabel.Location =
            new Point(25, 145);

        accountNumberTextLabel.Name =
            "accountNumberTextLabel";

        accountNumberTextLabel.Text =
            "Account number:";

        accountNumberValueLabel.AutoSize = true;

        accountNumberValueLabel.Font =
            new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold
            );

        accountNumberValueLabel.Location =
            new Point(155, 145);

        accountNumberValueLabel.Name =
            "accountNumberValueLabel";

        accountNumberValueLabel.Text = "-";

        balanceTextLabel.AutoSize = true;

        balanceTextLabel.Location =
            new Point(25, 190);

        balanceTextLabel.Name =
            "balanceTextLabel";

        balanceTextLabel.Text = "Balance:";

        balanceValueLabel.AutoSize = true;

        balanceValueLabel.Font =
            new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold
            );

        balanceValueLabel.Location =
            new Point(100, 190);

        balanceValueLabel.Name =
            "balanceValueLabel";

        balanceValueLabel.Text = "$0.00";

        transactionPanel.BackColor =
            Color.White;

        transactionPanel.BorderStyle =
            BorderStyle.FixedSingle;

        transactionPanel.Controls.Add(
            transactionHeadingLabel
        );

        transactionPanel.Controls.Add(
            amountTextLabel
        );

        transactionPanel.Controls.Add(
            amountTextBox
        );

        transactionPanel.Controls.Add(
            depositButton
        );

        transactionPanel.Controls.Add(
            withdrawButton
        );

        transactionPanel.Controls.Add(
            interestButton
        );

        transactionPanel.Location =
            new Point(620, 215);

        transactionPanel.Name =
            "transactionPanel";

        transactionPanel.Size =
            new Size(555, 245);

        transactionHeadingLabel.AutoSize =
            true;

        transactionHeadingLabel.Font =
            new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold
            );

        transactionHeadingLabel.ForeColor =
            Color.FromArgb(23, 63, 62);

        transactionHeadingLabel.Location =
            new Point(25, 15);

        transactionHeadingLabel.Name =
            "transactionHeadingLabel";

        transactionHeadingLabel.Text =
            "Transaction";

        amountTextLabel.AutoSize = true;

        amountTextLabel.Location =
            new Point(25, 60);

        amountTextLabel.Name =
            "amountTextLabel";

        amountTextLabel.Text = "Amount";

        amountTextBox.Location =
            new Point(25, 88);

        amountTextBox.Name =
            "amountTextBox";

        amountTextBox.PlaceholderText =
            "Enter amount";

        amountTextBox.Size =
            new Size(500, 30);

        depositButton.BackColor =
            Color.FromArgb(29, 122, 120);

        depositButton.FlatStyle =
            FlatStyle.Flat;

        depositButton.Font =
            new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold
            );

        depositButton.ForeColor =
            Color.White;

        depositButton.Location =
            new Point(25, 155);

        depositButton.Name =
            "depositButton";

        depositButton.Size =
            new Size(150, 48);

        depositButton.Text = "Deposit";

        depositButton.UseVisualStyleBackColor =
            false;

        depositButton.Click +=
            DepositClicked;

        withdrawButton.BackColor =
            Color.White;

        withdrawButton.FlatStyle =
            FlatStyle.Flat;

        withdrawButton.Font =
            new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold
            );

        withdrawButton.ForeColor =
            Color.FromArgb(23, 63, 62);

        withdrawButton.Location =
            new Point(195, 155);

        withdrawButton.Name =
            "withdrawButton";

        withdrawButton.Size =
            new Size(150, 48);

        withdrawButton.Text = "Withdraw";

        withdrawButton.UseVisualStyleBackColor =
            false;

        withdrawButton.Click +=
            WithdrawClicked;

        interestButton.BackColor =
            Color.FromArgb(242, 201, 76);

        interestButton.FlatStyle =
            FlatStyle.Flat;

        interestButton.Font =
            new Font(
                "Segoe UI",
                10F,
                FontStyle.Bold
            );

        interestButton.ForeColor =
            Color.FromArgb(23, 63, 62);

        interestButton.Location =
            new Point(365, 155);

        interestButton.Name =
            "interestButton";

        interestButton.Size =
            new Size(160, 48);

        interestButton.Text =
            "Add Interest";

        interestButton.UseVisualStyleBackColor =
            false;

        interestButton.Click +=
            InterestClicked;

        historyPanel.BackColor = Color.White;
        historyPanel.BorderStyle =
            BorderStyle.FixedSingle;

        historyPanel.Controls.Add(
            historyHeadingLabel
        );

        historyPanel.Controls.Add(
            historyListBox
        );

        historyPanel.Controls.Add(
            statusTextLabel
        );

        historyPanel.Controls.Add(
            statusValueLabel
        );

        historyPanel.Location =
            new Point(175, 485);

        historyPanel.Name =
            "historyPanel";

        historyPanel.Size =
            new Size(1000, 240);

        historyHeadingLabel.AutoSize = true;

        historyHeadingLabel.Font =
            new Font(
                "Segoe UI",
                12F,
                FontStyle.Bold
            );

        historyHeadingLabel.ForeColor =
            Color.FromArgb(23, 63, 62);

        historyHeadingLabel.Location =
            new Point(25, 15);

        historyHeadingLabel.Name =
            "historyHeadingLabel";

        historyHeadingLabel.Text =
            "Transaction History";

        historyListBox.BorderStyle =
            BorderStyle.FixedSingle;

        historyListBox.FormattingEnabled =
            true;

        historyListBox.ItemHeight = 20;

        historyListBox.Location =
            new Point(25, 55);

        historyListBox.Name =
            "historyListBox";

        historyListBox.Size =
            new Size(650, 144);

        statusTextLabel.AutoSize = true;

        statusTextLabel.Location =
            new Point(710, 55);

        statusTextLabel.Name =
            "statusTextLabel";

        statusTextLabel.Text = "Status";

        statusValueLabel.BackColor =
            Color.FromArgb(232, 244, 243);

        statusValueLabel.BorderStyle =
            BorderStyle.FixedSingle;

        statusValueLabel.Location =
            new Point(710, 82);

        statusValueLabel.Name =
            "statusValueLabel";

        statusValueLabel.Size =
            new Size(260, 90);

        statusValueLabel.Text = "Ready";

        statusValueLabel.TextAlign =
            ContentAlignment.MiddleCenter;

        AutoScaleDimensions =
            new SizeF(8F, 20F);

        AutoScaleMode =
            AutoScaleMode.Font;

        BackColor = Color.White;

        ClientSize =
            new Size(1200, 760);

        Controls.Add(sidePanel);
        Controls.Add(customerPanel);
        Controls.Add(accountPanel);
        Controls.Add(transactionPanel);
        Controls.Add(historyPanel);

        Font = new Font("Segoe UI", 10F);
        ForeColor = Color.FromArgb(23, 63, 62);

        FormBorderStyle =
            FormBorderStyle.FixedSingle;

        MaximizeBox = false;
        Name = "Form1";

        StartPosition =
            FormStartPosition.CenterScreen;

        Text = "Bank App";

        sidePanel.ResumeLayout(false);

        customerPanel.ResumeLayout(false);
        customerPanel.PerformLayout();

        accountPanel.ResumeLayout(false);
        accountPanel.PerformLayout();

        transactionPanel.ResumeLayout(false);
        transactionPanel.PerformLayout();

        historyPanel.ResumeLayout(false);
        historyPanel.PerformLayout();

        ResumeLayout(false);
    }
}