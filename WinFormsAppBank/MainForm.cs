
// Main Form
using System.ComponentModel;

public partial class MainForm : Form
{
    private readonly IBankingService _bankingService;
    private BindingList<Account> _accountsBindingList;

    // UI Controls
    private TabControl tabControl1;
    private TabPage tabCreateAccount;
    private TabPage tabViewAccounts;
    private TabPage tabTransactions;
    private Label label1;
    private TextBox txtAccountHolder;
    private Label label2;
    private ComboBox cmbAccountType;
    private Label label3;
    private TextBox txtInitialBalance;
    private Button btnCreateAccount;
    private DataGridView dataGridViewAccounts;
    private Label lblTotalAccounts;
    private Label label4;
    private TextBox txtDepositAccount;
    private Label label5;
    private TextBox txtDepositAmount;
    private Button btnDeposit;
    private Label label6;
    private TextBox txtWithdrawAccount;
    private Label label7;
    private TextBox txtWithdrawAmount;
    private Button btnWithdraw;
    private Label label8;
    private TextBox txtFromAccount;
    private Label label9;
    private TextBox txtToAccount;
    private Label label10;
    private TextBox txtTransferAmount;
    private Button btnTransfer;

    public MainForm()
    {
        InitializeComponent();
        _bankingService = new BankingService.(new InMemoryAccountRepository());
        InitializeDataGridView();
        RefreshAccountsList();
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();

        // Main Form
        this.Text = "Banking System";
        this.Size = new Size(800, 600);
        this.StartPosition = FormStartPosition.CenterScreen;

        // Tab Control
        tabControl1 = new TabControl();
        tabControl1.Dock = DockStyle.Fill;
        tabControl1.Location = new Point(0, 0);
        tabControl1.Size = new Size(800, 600);

        // Create Account Tab
        tabCreateAccount = new TabPage();
        tabCreateAccount.Text = "Create Account";
        tabCreateAccount.Padding = new Padding(10);

        // View Accounts Tab
        tabViewAccounts = new TabPage();
        tabViewAccounts.Text = "View Accounts";
        tabViewAccounts.Padding = new Padding(10);

        // Transactions Tab
        tabTransactions = new TabPage();
        tabTransactions.Text = "Transactions";
        tabTransactions.Padding = new Padding(10);

        // Create Account Controls
        label1 = new Label();
        label1.Text = "Account Holder Name:";
        label1.Location = new Point(20, 20);
        label1.Size = new Size(150, 20);

        txtAccountHolder = new TextBox();
        txtAccountHolder.Location = new Point(180, 20);
        txtAccountHolder.Size = new Size(200, 20);

        label2 = new Label();
        label2.Text = "Account Type:";
        label2.Location = new Point(20, 50);
        label2.Size = new Size(150, 20);

        cmbAccountType = new ComboBox();
        cmbAccountType.Location = new Point(180, 50);
        cmbAccountType.Size = new Size(200, 20);
        cmbAccountType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbAccountType.Items.AddRange(new object[] { "Savings", "Current" });

        label3 = new Label();
        label3.Text = "Initial Balance:";
        label3.Location = new Point(20, 80);
        label3.Size = new Size(150, 20);

        txtInitialBalance = new TextBox();
        txtInitialBalance.Location = new Point(180, 80);
        txtInitialBalance.Size = new Size(200, 20);
        txtInitialBalance.Text = "0";

        btnCreateAccount = new Button();
        btnCreateAccount.Text = "Create Account";
        btnCreateAccount.Location = new Point(180, 110);
        btnCreateAccount.Size = new Size(100, 30);
        btnCreateAccount.Click += btnCreateAccount_Click;

        // Add controls to Create Account tab
        tabCreateAccount.Controls.AddRange(new Control[] {
                label1, txtAccountHolder, label2, cmbAccountType,
                label3, txtInitialBalance, btnCreateAccount
            });

        // View Accounts Controls
        dataGridViewAccounts = new DataGridView();
        dataGridViewAccounts.Location = new Point(20, 20);
        dataGridViewAccounts.Size = new Size(740, 400);
        dataGridViewAccounts.ReadOnly = true;
        dataGridViewAccounts.AllowUserToAddRows = false;
        dataGridViewAccounts.AllowUserToDeleteRows = false;
        dataGridViewAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewAccounts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        lblTotalAccounts = new Label();
        lblTotalAccounts.Text = "Total Accounts: 0";
        lblTotalAccounts.Location = new Point(20, 430);
        lblTotalAccounts.Size = new Size(200, 20);

        // Add controls to View Accounts tab
        tabViewAccounts.Controls.AddRange(new Control[] {
                dataGridViewAccounts, lblTotalAccounts
            });

        // Transactions Tab Controls - Deposit Section
        label4 = new Label();
        label4.Text = "Deposit";
        label4.Font = new Font("Arial", 10, FontStyle.Bold);
        label4.Location = new Point(20, 20);
        label4.Size = new Size(100, 20);

        Label labelDepositAcc = new Label();
        labelDepositAcc.Text = "Account Number:";
        labelDepositAcc.Location = new Point(20, 50);
        labelDepositAcc.Size = new Size(100, 20);

        txtDepositAccount = new TextBox();
        txtDepositAccount.Location = new Point(130, 50);
        txtDepositAccount.Size = new Size(150, 20);

        label5 = new Label();
        label5.Text = "Amount:";
        label5.Location = new Point(20, 80);
        label5.Size = new Size(100, 20);

        txtDepositAmount = new TextBox();
        txtDepositAmount.Location = new Point(130, 80);
        txtDepositAmount.Size = new Size(150, 20);

        btnDeposit = new Button();
        btnDeposit.Text = "Deposit";
        btnDeposit.Location = new Point(130, 110);
        btnDeposit.Size = new Size(80, 30);
        btnDeposit.Click += btnDeposit_Click;

        // Withdraw Section
        label6 = new Label();
        label6.Text = "Withdraw";
        label6.Font = new Font("Arial", 10, FontStyle.Bold);
        label6.Location = new Point(300, 20);
        label6.Size = new Size(100, 20);

        Label labelWithdrawAcc = new Label();
        labelWithdrawAcc.Text = "Account Number:";
        labelWithdrawAcc.Location = new Point(300, 50);
        labelWithdrawAcc.Size = new Size(100, 20);

        txtWithdrawAccount = new TextBox();
        txtWithdrawAccount.Location = new Point(410, 50);
        txtWithdrawAccount.Size = new Size(150, 20);

        label7 = new Label();
        label7.Text = "Amount:";
        label7.Location = new Point(300, 80);
        label7.Size = new Size(100, 20);

        txtWithdrawAmount = new TextBox();
        txtWithdrawAmount.Location = new Point(410, 80);
        txtWithdrawAmount.Size = new Size(150, 20);

        btnWithdraw = new Button();
        btnWithdraw.Text = "Withdraw";
        btnWithdraw.Location = new Point(410, 110);
        btnWithdraw.Size = new Size(80, 30);
        btnWithdraw.Click += btnWithdraw_Click;

        // Transfer Section
        label8 = new Label();
        label8.Text = "Transfer";
        label8.Font = new Font("Arial", 10, FontStyle.Bold);
        label8.Location = new Point(20, 160);
        label8.Size = new Size(100, 20);

        Label labelFromAcc = new Label();
        labelFromAcc.Text = "From Account:";
        labelFromAcc.Location = new Point(20, 190);
        labelFromAcc.Size = new Size(100, 20);

        txtFromAccount = new TextBox();
        txtFromAccount.Location = new Point(130, 190);
        txtFromAccount.Size = new Size(150, 20);

        label9 = new Label();
        label9.Text = "To Account:";
        label9.Location = new Point(20, 220);
        label9.Size = new Size(100, 20);

        txtToAccount = new TextBox();
        txtToAccount.Location = new Point(130, 220);
        txtToAccount.Size = new Size(150, 20);

        label10 = new Label();
        label10.Text = "Amount:";
        label10.Location = new Point(20, 250);
        label10.Size = new Size(100, 20);

        txtTransferAmount = new TextBox();
        txtTransferAmount.Location = new Point(130, 250);
        txtTransferAmount.Size = new Size(150, 20);

        btnTransfer = new Button();
        btnTransfer.Text = "Transfer";
        btnTransfer.Location = new Point(130, 280);
        btnTransfer.Size = new Size(80, 30);
        btnTransfer.Click += btnTransfer_Click;

        // Add controls to Transactions tab
        tabTransactions.Controls.AddRange(new Control[] {
                label4, labelDepositAcc, txtDepositAccount, label5, txtDepositAmount, btnDeposit,
                label6, labelWithdrawAcc, txtWithdrawAccount, label7, txtWithdrawAmount, btnWithdraw,
                label8, labelFromAcc, txtFromAccount, label9, txtToAccount, label10, txtTransferAmount, btnTransfer
            });

        // Add tabs to tab control
        tabControl1.TabPages.AddRange(new TabPage[] {
                tabCreateAccount, tabViewAccounts, tabTransactions
            });

        // Add tab control to form
        this.Controls.Add(tabControl1);

        this.ResumeLayout(false);
    }

    private void InitializeDataGridView()
    {
        _accountsBindingList = new BindingList<Account>();
        dataGridViewAccounts.DataSource = _accountsBindingList;
        dataGridViewAccounts.AutoGenerateColumns = false;
        dataGridViewAccounts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        // Clear existing columns
        dataGridViewAccounts.Columns.Clear();

        // Configure columns
        dataGridViewAccounts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "AccountNumber",
            HeaderText = "Account Number",
            Name = "colAccountNumber",
            ReadOnly = true
        });

        dataGridViewAccounts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "AccountHolderName",
            HeaderText = "Account Holder",
            Name = "colAccountHolder",
            ReadOnly = true
        });

        dataGridViewAccounts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "AccountType",
            HeaderText = "Account Type",
            Name = "colAccountType",
            ReadOnly = true
        });

        dataGridViewAccounts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "Balance",
            HeaderText = "Balance",
            Name = "colBalance",
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" }
        });

        dataGridViewAccounts.Columns.Add(new DataGridViewTextBoxColumn
        {
            DataPropertyName = "CreatedDate",
            HeaderText = "Created Date",
            Name = "colCreatedDate",
            ReadOnly = true,
            DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
        });
    }

    private void RefreshAccountsList()
    {
        _accountsBindingList.Clear();
        foreach (var account in _bankingService.GetAllAccounts())
        {
            _accountsBindingList.Add(account);
        }
        lblTotalAccounts.Text = $"Total Accounts: {_accountsBindingList.Count}";
    }

    private void btnCreateAccount_Click(object sender, EventArgs e)
    {
        try
        {
            string accountHolderName = txtAccountHolder.Text.Trim();
            string accountType = cmbAccountType.SelectedItem?.ToString();
            decimal initialBalance;

            if (string.IsNullOrWhiteSpace(accountHolderName))
            {
                MessageBox.Show("Please enter account holder name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(accountType))
            {
                MessageBox.Show("Please select account type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtInitialBalance.Text, out initialBalance) || initialBalance < 0)
            {
                MessageBox.Show("Please enter a valid initial balance.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var account = _bankingService.CreateAccount(accountHolderName, accountType, initialBalance);

            MessageBox.Show($"Account created successfully!\nAccount Number: {account.AccountNumber}",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearCreateAccountForm();
            RefreshAccountsList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error creating account: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDeposit_Click(object sender, EventArgs e)
    {
        PerformTransaction("deposit");
    }

    private void btnWithdraw_Click(object sender, EventArgs e)
    {
        PerformTransaction("withdraw");
    }

    private void btnTransfer_Click(object sender, EventArgs e)
    {
        try
        {
            string fromAccount = txtFromAccount.Text.Trim();
            string toAccount = txtToAccount.Text.Trim();
            decimal amount;

            if (string.IsNullOrWhiteSpace(fromAccount) || string.IsNullOrWhiteSpace(toAccount))
            {
                MessageBox.Show("Please enter both account numbers.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtTransferAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid transfer amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_bankingService.Transfer(fromAccount, toAccount, amount))
            {
                MessageBox.Show("Transfer completed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearTransactionForms();
                RefreshAccountsList();
            }
            else
            {
                MessageBox.Show("Transfer failed. Please check account balances.", "Transfer Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error during transfer: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PerformTransaction(string transactionType)
    {
        try
        {
            string accountNumber = transactionType == "deposit" ?
                txtDepositAccount.Text.Trim() : txtWithdrawAccount.Text.Trim();

            string amountText = transactionType == "deposit" ?
                txtDepositAmount.Text : txtWithdrawAmount.Text;

            decimal amount;

            if (string.IsNullOrWhiteSpace(accountNumber))
            {
                MessageBox.Show("Please enter account number.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(amountText, out amount) || amount <= 0)
            {
                MessageBox.Show("Please enter a valid amount.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool success = transactionType == "deposit" ?
                _bankingService.Deposit(accountNumber, amount) :
                _bankingService.Withdraw(accountNumber, amount);

            if (success)
            {
                MessageBox.Show($"{transactionType.ToUpper()} completed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearTransactionForms();
                RefreshAccountsList();
            }
            else
            {
                MessageBox.Show($"{transactionType.ToUpper()} failed. Please check account balance.",
                    "Transaction Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error during {transactionType}: {ex.Message}", "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ClearCreateAccountForm()
    {
        txtAccountHolder.Clear();
        cmbAccountType.SelectedIndex = -1;
        txtInitialBalance.Text = "0";
    }

    private void ClearTransactionForms()
    {
        txtDepositAccount.Clear();
        txtDepositAmount.Clear();
        txtWithdrawAccount.Clear();
        txtWithdrawAmount.Clear();
        txtFromAccount.Clear();
        txtToAccount.Clear();
        txtTransferAmount.Clear();
    }
}