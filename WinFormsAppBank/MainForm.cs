using BankingApp;

public partial class MainForm : Form
{
    private Bank bank = new Bank();
    private Account currentAccount;

    public MainForm()
    {

    
        

        //throw new NotImplementedException();
        ShowMainMenu();
    }

    private void ShowMainMenu()
    {
        this.Text = "F&k Bank LTD";
        this.Controls.Clear();

        Label welcomeLabel = new Label { Text = "Welcome To F&k Bank LTD ", Location = new System.Drawing.Point(10, 10), AutoSize = true , ForeColor = Color.Black};

          
        Button createButton = new Button { Text = "Create New Account", Location = new System.Drawing.Point(10, 40), Width = 150 };
        Button loginButton = new Button { Text = "Login Existing Account", Location = new System.Drawing.Point(10, 70), Width = 150 };
        Button exitButton = new Button { Text = "Exit", Location = new System.Drawing.Point(10, 100), Width = 150 };


        BackgroundImage = Image.FromFile("C:\\Users\\USER\\Downloads\\bank3.jpg");
        this.BackgroundImageLayout = ImageLayout.Stretch;

        createButton.Click += (s, e) => ShowCreateAccount();
        loginButton.Click += (s, e) => ShowLogin();
        exitButton.Click += (s, e) => Application.Exit();

        this.Controls.AddRange(new Control[] { welcomeLabel, createButton, loginButton, exitButton });
    }

    private void ShowCreateAccount()
    {
        this.Controls.Clear();

        Label nameLabel = new Label { Text = "Enter Fullname:", Location = new System.Drawing.Point(10, 10) };
        TextBox nameTextBox = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 200 };

        Label userLabel = new Label { Text = "Enter Username:", Location = new System.Drawing.Point(10, 60) };
        TextBox userTextBox = new TextBox { Location = new System.Drawing.Point(10, 80), Width = 200 };

        Label pinLabel = new Label { Text = "Enter Pin:", Location = new System.Drawing.Point(10, 110) };
        TextBox pinTextBox = new TextBox { Location = new System.Drawing.Point(10, 130), Width = 200, PasswordChar = '*' };

        Label typeLabel = new Label { Text = "Account Type:", Location = new System.Drawing.Point(10, 160) };
        ComboBox typeComboBox = new ComboBox { Location = new System.Drawing.Point(10, 180), Width = 200 };
        typeComboBox.Items.AddRange(new string[] { "Saving", "Current" });
        typeComboBox.SelectedIndex = 0;

        Button createBtn = new Button { Text = "Create Account", Location = new System.Drawing.Point(10, 210) };
        Button backBtn = new Button { Text = "Back to Menu", Location = new System.Drawing.Point(120, 210) };

        createBtn.Click += (s, e) =>
        {
            string accountName = nameTextBox.Text;
            string userName = userTextBox.Text;
            if (int.TryParse(pinTextBox.Text, out int pin) && !string.IsNullOrEmpty(accountName) && !string.IsNullOrEmpty(userName))
            {
                Account newAccount = bank.CreateAccount(accountName, userName, pin, typeComboBox.SelectedItem.ToString());
                MessageBox.Show($"Account Created!\nAccount Number: {newAccount.AccountNumber}");
                ShowMainMenu();
            }
            else
            {
                MessageBox.Show("Invalid input. Please try again.");
            }
        };

        backBtn.Click += (s, e) => ShowMainMenu();

        this.Controls.AddRange(new Control[] { nameLabel, nameTextBox, userLabel, userTextBox, pinLabel, pinTextBox, typeLabel, typeComboBox, createBtn, backBtn });
    }

    private void ShowLogin()
    {
        this.Controls.Clear();

        Label userLabel = new Label { Text = "Enter Username:", Location = new System.Drawing.Point(10, 10) };
        TextBox userTextBox = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 200 };

        Label pinLabel = new Label { Text = "Enter PIN", Location = new System.Drawing.Point(10, 10) };
        TextBox accountTextBox = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 200 };

        Button enterBtn = new Button { Text = "Enter", Location = new System.Drawing.Point(10, 60) };

        Button loginBtn = new Button { Text = "Login", Location = new System.Drawing.Point(10, 60) };
        Button backBtn = new Button { Text = "Back to Menu", Location = new System.Drawing.Point(120, 60) };

        loginBtn.Click += (s, e) =>
        {
            string userName = userTextBox.Text;
            string accountNumber = userTextBox.Text;
            string pin = userTextBox.Text;
            currentAccount = bank.Login(userName);
            if (currentAccount != null)
            {
                ShowAccountMenu();
            }
            else
            {
                MessageBox.Show("Account not found. Please create an account first.");
                ShowMainMenu();
            }
        };

        backBtn.Click += (s, e) => ShowMainMenu();

        this.Controls.AddRange(new Control[] { userLabel, userTextBox, loginBtn, backBtn });
    }

    private void ShowAccountMenu()
    {
        this.Controls.Clear();

        Label welcomeLabel = new Label { Text = $"Welcome {currentAccount.AccountName}\nBalance: {currentAccount.GetBalance():C}", Location = new System.Drawing.Point(10, 10), AutoSize = true };

        Button checkBalanceBtn = new Button { Text = "Check Balance", Location = new System.Drawing.Point(10, 60), Width = 150 };
        Button depositBtn = new Button { Text = "Deposit Money", Location = new System.Drawing.Point(10, 90), Width = 150 };
        Button withdrawBtn = new Button { Text = "Withdraw Money", Location = new System.Drawing.Point(10, 120), Width = 150 };
        Button transferBtn = new Button { Text = "Transfer Money", Location = new System.Drawing.Point(10, 150), Width = 150 };
        Button logoutBtn = new Button { Text = "Logout", Location = new System.Drawing.Point(10, 180), Width = 150 };


        checkBalanceBtn.Click += (s, e) => MessageBox.Show($"Balance: {currentAccount.GetBalance():C}");
        depositBtn.Click += (s, e) => ShowDeposit();
        withdrawBtn.Click += (s, e) => ShowWithdraw();
        transferBtn.Click += (s, e) => ShowTransfer();
        logoutBtn.Click += (s, e) => ShowMainMenu();

        this.Controls.AddRange(new Control[] { welcomeLabel, checkBalanceBtn, depositBtn, withdrawBtn, transferBtn, logoutBtn });
    }

    private void ShowDeposit()
    {
        this.Controls.Clear();

        Label amountLabel = new Label { Text = "Enter amount to deposit:", Location = new System.Drawing.Point(10, 10) };
        TextBox amountTextBox = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 200 };

        Button depositBtn = new Button { Text = "Deposit", Location = new System.Drawing.Point(10, 60) };
        Button backBtn = new Button { Text = "Back", Location = new System.Drawing.Point(120, 60) };

        depositBtn.Click += (s, e) =>
        {
            if (decimal.TryParse(amountTextBox.Text, out decimal amount))
            {
                currentAccount.Deposit(amount);
                MessageBox.Show("Deposit successful!");
                ShowAccountMenu();
            }
            else
            {
                MessageBox.Show("Invalid amount.");
            }
        };

        backBtn.Click += (s, e) => ShowAccountMenu();

        this.Controls.AddRange(new Control[] { amountLabel, amountTextBox, depositBtn, backBtn });
    }

    private void ShowWithdraw()
    {
        this.Controls.Clear();

        Label amountLabel = new Label { Text = "Enter amount to withdraw:", Location = new System.Drawing.Point(10, 10) };
        TextBox amountTextBox = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 200 };

        Label pinLabel = new Label { Text = "Enter Pin:", Location = new System.Drawing.Point(10, 60) };
        TextBox pinTextBox = new TextBox { Location = new System.Drawing.Point(10, 80), Width = 200, PasswordChar = '*' };

        Button withdrawBtn = new Button { Text = "Withdraw", Location = new System.Drawing.Point(10, 110) };
        Button backBtn = new Button { Text = "Back", Location = new System.Drawing.Point(120, 110) };

        withdrawBtn.Click += (s, e) =>
        {
            if (decimal.TryParse(amountTextBox.Text, out decimal amount) && int.TryParse(pinTextBox.Text, out int pin))
            {
                if (currentAccount.Withdraw(amount, pin))
                {
                    MessageBox.Show("Withdrawal successful!");
                }
                else
                {
                    MessageBox.Show("Insufficient funds or invalid pin.");
                }
                ShowAccountMenu();
            }
            else
            {
                MessageBox.Show("Invalid input.");
            }
        };

        backBtn.Click += (s, e) => ShowAccountMenu();

        this.Controls.AddRange(new Control[] { amountLabel, amountTextBox, pinLabel, pinTextBox, withdrawBtn, backBtn });
    }

    private void ShowTransfer()
    {
        this.Controls.Clear();

        Label recipientLabel = new Label { Text = "Enter recipient Username:", Location = new System.Drawing.Point(10, 10) };
        TextBox recipientTextBox = new TextBox { Location = new System.Drawing.Point(10, 30), Width = 200 };

        Label amountLabel = new Label { Text = "Enter amount to transfer:", Location = new System.Drawing.Point(10, 60) };
        TextBox amountTextBox = new TextBox { Location = new System.Drawing.Point(10, 80), Width = 200 };

        Label pinLabel = new Label { Text = "Enter Pin:", Location = new System.Drawing.Point(10, 110) };
        TextBox pinTextBox = new TextBox { Location = new System.Drawing.Point(10, 130), Width = 200, PasswordChar = '*' };

        Button transferBtn = new Button { Text = "Transfer", Location = new System.Drawing.Point(10, 160) };
        Button backBtn = new Button { Text = "Back", Location = new System.Drawing.Point(120, 160) };

        transferBtn.Click += (s, e) =>
        {
            string recipientUserName = recipientTextBox.Text;
            Account recipient = bank.FindAccount(recipientUserName);
            if (recipient != null && recipient != currentAccount && decimal.TryParse(amountTextBox.Text, out decimal amount) && int.TryParse(pinTextBox.Text, out int pin))
            {
                if (currentAccount.Transfer(recipient, amount, pin))
                {
                    MessageBox.Show("Transfer successful!");
                }
                else
                {
                    MessageBox.Show("Transfer failed. Check balance or pin.");
                }
            }
            else
            {
                MessageBox.Show("Invalid recipient or input. Cannot transfer to yourself.");
            }
            ShowAccountMenu();
        };

        backBtn.Click += (s, e) => ShowAccountMenu();

        this.Controls.AddRange(new Control[] { recipientLabel, recipientTextBox, amountLabel, amountTextBox, pinLabel, pinTextBox, transferBtn, backBtn });
    }
}