using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CSharpBankingSystem;

public class MainForm : Form
{
    private readonly BankService _bank = new();
    private string? _currentAcc;
    private bool _isManagerMode;

    // Color Palette
    private static readonly Color BgDark = Color.FromArgb(15, 23, 42);
    private static readonly Color CardDark = Color.FromArgb(30, 41, 59);
    private static readonly Color BgLight = Color.FromArgb(241, 245, 249);
    private static readonly Color CardWhite = Color.White;
    private static readonly Color AccentBlue = Color.FromArgb(37, 99, 235);
    private static readonly Color AccentGreen = Color.FromArgb(5, 150, 105);
    private static readonly Color AccentAmber = Color.FromArgb(217, 119, 6);
    private static readonly Color AccentPurple = Color.FromArgb(124, 58, 237);
    private static readonly Color AccentTeal = Color.FromArgb(13, 148, 136);
    private static readonly Color TextDark = Color.FromArgb(15, 23, 42);
    private static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
    private static readonly Color BorderGray = Color.FromArgb(203, 213, 225);

    // Screens
    private readonly Panel _authPanel = new() { Dock = DockStyle.Fill, BackColor = BgLight };
    private readonly Panel _dashboardPanel = new() { Dock = DockStyle.Fill, BackColor = BgLight, Visible = false };
    private readonly Panel _staffMgrPanel = new() { Dock = DockStyle.Fill, BackColor = BgLight, Visible = false };

    // Auth Inputs
    private readonly TextBox _loginAccBox = CreateStyledInput("e.g. 48291034");
    private readonly TextBox _loginPinBox = CreateStyledInput("4-Digit PIN", isPin: true);

    private readonly TextBox _regNameBox = CreateStyledInput("Full Name (e.g. Yash)");
    private readonly TextBox _regAgeBox = CreateStyledInput("Age (e.g. 22)");
    private readonly TextBox _regPhoneBox = CreateStyledInput("Registered Phone Number");
    private readonly ComboBox _regTypeBox = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Font = new Font("Segoe UI", 10f),
        BackColor = Color.FromArgb(248, 250, 252)
    };
    private readonly TextBox _regPinBox = CreateStyledInput("4-Digit PIN", isPin: true);
    private readonly TextBox _regDepositBox = CreateStyledInput("Initial Deposit (Rs)");

    // Customer Dashboard Controls
    private readonly Label _avatarLabel = new();
    private readonly Label _welcomeLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = Color.White };
    private readonly Label _accBadgeLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(148, 163, 184) };
    private readonly Label _contactBadgeLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = Color.FromArgb(148, 163, 184) };
    private readonly Label _balanceLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 24, FontStyle.Bold), ForeColor = Color.White };
    private readonly TextBox _amountBox = CreateStyledInput("Amount (Rs)");
    private readonly TextBox _recipientBox = CreateStyledInput("Recipient Name or 8-Digit Acc #");
    private readonly Label _recipientStatusLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = TextMuted };
    private readonly DataGridView _historyGrid = new();

    // Staff & Manager Controls
    private readonly Label _roleBannerTitle = new() { AutoSize = true, Font = new Font("Segoe UI", 13, FontStyle.Bold), ForeColor = Color.White };
    private readonly Label _kpi1Title = new() { AutoSize = true, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(148, 163, 184) };
    private readonly Label _kpi1Val = new() { AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White };
    private readonly Label _kpi2Title = new() { AutoSize = true, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(148, 163, 184) };
    private readonly Label _kpi2Val = new() { AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.FromArgb(52, 211, 153) };
    private readonly Label _kpi3Title = new() { AutoSize = true, Font = new Font("Segoe UI", 8f, FontStyle.Bold), ForeColor = Color.FromArgb(148, 163, 184) };
    private readonly Label _kpi3Val = new() { AutoSize = true, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White };

    private readonly TextBox _searchBox = CreateStyledInput("Search by name, phone, or account #...");
    private readonly Button _freezeBtn = CreateActionButton("Freeze / Unfreeze", AccentAmber, 480, 10, 140);
    private readonly Button _resetPinBtn = CreateActionButton("Reset PIN", AccentBlue, 628, 10, 95);
    private readonly Button _deleteAccBtn = CreateActionButton("Delete", Color.Crimson, 731, 10, 90);
    private readonly DataGridView _accountsGrid = new();
    private readonly DataGridView _auditTxGrid = new();

    public MainForm()
    {
        Text = "NovaBank - Customer, Staff & Manager Banking Suite";
        Size = new Size(940, 710);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Font = new Font("Segoe UI", 10);
        DoubleBuffered = true;

        BuildAuthScreen();
        BuildDashboardScreen();
        BuildStaffManagerScreen();

        Controls.Add(_authPanel);
        Controls.Add(_dashboardPanel);
        Controls.Add(_staffMgrPanel);
    }

    private void BuildAuthScreen()
    {
        var hero = new Panel { Dock = DockStyle.Top, Height = 125, BackColor = BgDark };
        var brandTitle = new Label
        {
            Text = "NOVABANK INDIA",
            Font = new Font("Segoe UI", 20, FontStyle.Bold),
            ForeColor = Color.White,
            AutoSize = true,
            Location = new Point(44, 24)
        };
        var brandSub = new Label
        {
            Text = "Saving, Current & Fixed Deposit Accounts  |  Transfer by Name  |  Role-Based Access",
            Font = new Font("Segoe UI", 9.5f),
            ForeColor = Color.FromArgb(148, 163, 184),
            AutoSize = true,
            Location = new Point(46, 68)
        };

        var staffBtn = new Button
        {
            Text = "Employee Portal (EW)",
            Location = new Point(525, 38),
            Size = new Size(170, 42),
            BackColor = AccentTeal,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        staffBtn.FlatAppearance.BorderSize = 0;
        staffBtn.Click += (_, _) => PromptRoleLogin(isManager: false);

        var managerBtn = new Button
        {
            Text = "Manager Portal (MG)",
            Location = new Point(708, 38),
            Size = new Size(180, 42),
            BackColor = AccentPurple,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        managerBtn.FlatAppearance.BorderSize = 0;
        managerBtn.Click += (_, _) => PromptRoleLogin(isManager: true);

        hero.Controls.AddRange(new Control[] { brandTitle, brandSub, staffBtn, managerBtn });

        // Left Card: Existing Customer Sign In
        var loginCard = CreateCard(44, 150, 390, 485);
        var loginTitle = new Label { Text = "Existing Customer Sign In", Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(28, 24) };
        var loginSub = new Label { Text = "Sign in to deposit, withdraw, or transfer funds", Font = new Font("Segoe UI", 9.5f), ForeColor = TextMuted, AutoSize = true, Location = new Point(28, 54) };

        var lblAcc = CreateFieldLabel("8-Digit Account Number", 28, 102);
        PositionInput(_loginAccBox, 28, 126, 334);

        var lblPin = CreateFieldLabel("4-Digit Security PIN", 28, 184);
        PositionInput(_loginPinBox, 28, 208, 334);

        var showLoginPin = new CheckBox { Text = "Show PIN", AutoSize = true, Font = new Font("Segoe UI", 8.5f), ForeColor = TextMuted, Location = new Point(28, 252) };
        showLoginPin.CheckedChanged += (_, _) => _loginPinBox.PasswordChar = showLoginPin.Checked ? '\0' : '*';

        var loginBtn = CreatePrimaryButton("Sign In to Account", AccentBlue, 28, 300, 334);
        loginBtn.Click += (_, _) => HandleLogin();
        _loginPinBox.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) HandleLogin(); };

        loginCard.Controls.AddRange(new Control[] { loginTitle, loginSub, lblAcc, _loginAccBox.Parent!, lblPin, _loginPinBox.Parent!, showLoginPin, loginBtn });

        // Right Card: New Customer Registration (Name, Age, Phone, Account Type, PIN, Deposit)
        var regCard = CreateCard(456, 150, 432, 485);
        var regTitle = new Label { Text = "New Customer Registration", Font = new Font("Segoe UI", 14.5f, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(28, 24) };
        var regSub = new Label { Text = "Open a Saving, Current, or Fixed Deposit account", Font = new Font("Segoe UI", 9.5f), ForeColor = TextMuted, AutoSize = true, Location = new Point(28, 54) };

        var lblName = CreateFieldLabel("Full Name", 28, 92);
        PositionInput(_regNameBox, 28, 114, 245);

        var lblAge = CreateFieldLabel("Age", 285, 92);
        PositionInput(_regAgeBox, 285, 114, 118);

        var lblPhone = CreateFieldLabel("Registered Phone Number", 28, 162);
        PositionInput(_regPhoneBox, 28, 184, 375);

        var lblType = CreateFieldLabel("Account Type", 28, 232);
        _regTypeBox.Items.AddRange(new object[] { "Saving", "Current", "Fixed Deposit" });
        _regTypeBox.SelectedIndex = 0;
        _regTypeBox.Location = new Point(28, 254);
        _regTypeBox.Size = new Size(180, 34);

        var lblRegPin = CreateFieldLabel("Set 4-Digit PIN", 223, 232);
        PositionInput(_regPinBox, 223, 254, 180);

        var lblInitDep = CreateFieldLabel("Initial Deposit (Rs)", 28, 302);
        PositionInput(_regDepositBox, 28, 324, 375);

        var regBtn = CreatePrimaryButton("Open New Account", AccentGreen, 28, 385, 375);
        regBtn.Click += (_, _) => HandleRegister();

        regCard.Controls.AddRange(new Control[]
        {
            regTitle, regSub,
            lblName, _regNameBox.Parent!,
            lblAge, _regAgeBox.Parent!,
            lblPhone, _regPhoneBox.Parent!,
            lblType, _regTypeBox,
            lblRegPin, _regPinBox.Parent!,
            lblInitDep, _regDepositBox.Parent!,
            regBtn
        });

        _authPanel.Controls.AddRange(new Control[] { hero, loginCard, regCard });
    }

    private void BuildDashboardScreen()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = BgDark };
        var logoSmall = new Label { Text = "NOVABANK INDIA", Font = new Font("Segoe UI", 13.5f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(32, 18) };

        var copyAccBtn = new Button
        {
            Text = "Copy Account #",
            Location = new Point(665, 15),
            Size = new Size(125, 34),
            BackColor = CardDark,
            ForeColor = Color.FromArgb(203, 213, 225),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        copyAccBtn.FlatAppearance.BorderColor = Color.FromArgb(71, 85, 105);
        copyAccBtn.Click += (_, _) =>
        {
            if (_currentAcc is not null)
            {
                Clipboard.SetText(_currentAcc);
                copyAccBtn.Text = "Copied!";
                var timer = new System.Windows.Forms.Timer { Interval = 1500 };
                timer.Tick += (_, _) => { copyAccBtn.Text = "Copy Account #"; timer.Stop(); };
                timer.Start();
            }
        };

        var logoutBtn = new Button
        {
            Text = "Sign Out",
            Location = new Point(800, 15),
            Size = new Size(95, 34),
            BackColor = Color.FromArgb(185, 28, 28),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        logoutBtn.FlatAppearance.BorderSize = 0;
        logoutBtn.Click += (_, _) =>
        {
            _currentAcc = null;
            _dashboardPanel.Visible = false;
            _authPanel.Visible = true;
        };
        topBar.Controls.AddRange(new Control[] { logoSmall, copyAccBtn, logoutBtn });

        var balanceCard = CreateCard(32, 84, 390, 225, BgDark);
        _avatarLabel.Size = new Size(46, 46);
        _avatarLabel.Location = new Point(24, 22);
        _avatarLabel.BackColor = AccentBlue;
        _avatarLabel.ForeColor = Color.White;
        _avatarLabel.Font = new Font("Segoe UI", 15, FontStyle.Bold);
        _avatarLabel.TextAlign = ContentAlignment.MiddleCenter;
        _avatarLabel.Paint += (_, e) =>
        {
            using var path = new GraphicsPath();
            path.AddEllipse(0, 0, _avatarLabel.Width - 1, _avatarLabel.Height - 1);
            _avatarLabel.Region = new Region(path);
        };

        _welcomeLabel.Location = new Point(82, 18);
        _accBadgeLabel.Location = new Point(84, 46);
        _contactBadgeLabel.Location = new Point(84, 68);

        var balCaption = new Label { Text = "AVAILABLE BALANCE", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = Color.FromArgb(52, 211, 153), AutoSize = true, Location = new Point(26, 118) };
        _balanceLabel.Location = new Point(22, 138);
        balanceCard.Controls.AddRange(new Control[] { _avatarLabel, _welcomeLabel, _accBadgeLabel, _contactBadgeLabel, balCaption, _balanceLabel });

        var actionCard = CreateCard(440, 84, 455, 225);
        var actionTitle = new Label { Text = "Move Money", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(22, 14) };

        var chip500 = CreatePresetChip("+500", 245, 14);
        var chip1000 = CreatePresetChip("+1000", 304, 14);
        var chip5000 = CreatePresetChip("+5000", 366, 14);
        chip500.Click += (_, _) => AddPresetAmount(500);
        chip1000.Click += (_, _) => AddPresetAmount(1000);
        chip5000.Click += (_, _) => AddPresetAmount(5000);

        PositionInput(_amountBox, 22, 48, 195);
        var depBtn = CreateActionButton("+ Deposit", AccentGreen, 227, 47, 98);
        var witBtn = CreateActionButton("- Withdraw", AccentAmber, 333, 47, 98);

        var toLabel = new Label { Text = "Transfer to (Customer Name or 8-Digit Account #)", Font = new Font("Segoe UI", 8.5f, FontStyle.Bold), ForeColor = TextMuted, AutoSize = true, Location = new Point(22, 98) };
        PositionInput(_recipientBox, 22, 118, 275);
        _recipientBox.TextChanged += (_, _) => VerifyRecipientLive();

        var txBtn = CreateActionButton("Send Money", AccentBlue, 307, 117, 124);

        _recipientStatusLabel.Location = new Point(24, 162);
        _recipientStatusLabel.Text = "Tip: Type a person's name or 8-digit account #";

        depBtn.Click += (_, _) => RunTransaction(() =>
        {
            if (!decimal.TryParse(_amountBox.Text, out decimal amt)) throw new Exception("Enter a valid numeric amount.");
            _bank.Deposit(_currentAcc!, amt);
        });

        witBtn.Click += (_, _) => RunTransaction(() =>
        {
            if (!decimal.TryParse(_amountBox.Text, out decimal amt)) throw new Exception("Enter a valid numeric amount.");
            _bank.Withdraw(_currentAcc!, amt);
        });

        txBtn.Click += (_, _) => RunTransaction(() =>
        {
            if (!decimal.TryParse(_amountBox.Text, out decimal amt)) throw new Exception("Enter a valid numeric amount.");
            var recipient = _bank.ResolveRecipient(_recipientBox.Text);
            _bank.Transfer(_currentAcc!, recipient.AccountNumber, amt);
            MessageBox.Show($"Successfully sent {BankService.FormatRupees(amt)} to {recipient.Name} (#{recipient.AccountNumber})!", "Transfer Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });

        actionCard.Controls.AddRange(new Control[] { actionTitle, chip500, chip1000, chip5000, _amountBox.Parent!, depBtn, witBtn, toLabel, _recipientBox.Parent!, txBtn, _recipientStatusLabel });

        var historyCard = CreateCard(32, 328, 863, 320);
        var histTitle = new Label { Text = "Recent Account Activity", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(22, 16) };

        StyleGrid(_historyGrid);
        _historyGrid.Location = new Point(22, 50);
        _historyGrid.Size = new Size(819, 250);

        historyCard.Controls.AddRange(new Control[] { histTitle, _historyGrid });
        _dashboardPanel.Controls.AddRange(new Control[] { topBar, balanceCard, actionCard, historyCard });
    }

    // --- STAFF (EW) & MANAGER (MG) PORTALS ---

    private void PromptRoleLogin(bool isManager)
    {
        string roleName = isManager ? "Bank Manager" : "Bank Employee (Staff)";
        string hint = isManager ? "Enter Manager Password (starts with MG, e.g. MG1234)" : "Enter Employee Password (starts with EW, e.g. EW1234)";

        using var dialog = new Form
        {
            Text = $"{roleName} Security Check",
            Size = new Size(410, 255),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = CardWhite,
            Font = new Font("Segoe UI", 10)
        };

        var nameLbl = new Label { Text = $"{roleName} Name", Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(24, 18) };
        var nameInput = new TextBox { PlaceholderText = "e.g. Yash", Font = new Font("Segoe UI", 10.5f), Location = new Point(24, 42), Width = 345 };

        var passLbl = new Label { Text = hint, Font = new Font("Segoe UI", 9f, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(24, 82) };
        var passInput = new TextBox { PasswordChar = '*', Font = new Font("Segoe UI", 11), Location = new Point(24, 106), Width = 345 };

        var unlockBtn = CreatePrimaryButton($"Enter {roleName} Portal", isManager ? AccentPurple : AccentTeal, 24, 154, 345);

        unlockBtn.Click += (_, _) =>
        {
            bool ok = isManager
                ? BankService.AuthenticateManager(passInput.Text)
                : BankService.AuthenticateStaff(passInput.Text);

            if (ok)
            {
                string staffName = string.IsNullOrWhiteSpace(nameInput.Text) ? roleName : nameInput.Text.Trim();
                _isManagerMode = isManager;
                _roleBannerTitle.Text = isManager
                    ? $"NOVABANK  |  MANAGER CONTROL CENTER ({staffName})"
                    : $"NOVABANK  |  EMPLOYEE STAFF PORTAL ({staffName})";
                dialog.DialogResult = DialogResult.OK;
                dialog.Close();
            }
            else
            {
                MessageBox.Show(
                    isManager ? "Invalid Manager password. Must start with 'MG'." : "Invalid Employee password. Must start with 'EW'.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        };
        dialog.AcceptButton = unlockBtn;
        dialog.Controls.AddRange(new Control[] { nameLbl, nameInput, passLbl, passInput, unlockBtn });

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            RefreshStaffManagerDashboard();
            _authPanel.Visible = false;
            _staffMgrPanel.Visible = true;
        }
    }

    private void BuildStaffManagerScreen()
    {
        var topBar = new Panel { Dock = DockStyle.Top, Height = 64, BackColor = BgDark };
        _roleBannerTitle.Location = new Point(32, 19);

        var exitBtn = new Button
        {
            Text = "Exit Portal",
            Location = new Point(765, 15),
            Size = new Size(130, 34),
            BackColor = Color.FromArgb(185, 28, 28),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = new Font("Segoe UI", 9f, FontStyle.Bold)
        };
        exitBtn.FlatAppearance.BorderSize = 0;
        exitBtn.Click += (_, _) =>
        {
            _staffMgrPanel.Visible = false;
            _authPanel.Visible = true;
        };
        topBar.Controls.AddRange(new Control[] { _roleBannerTitle, exitBtn });

        var kpi1 = CreateCard(32, 80, 260, 95, BgDark);
        _kpi1Title.Location = new Point(20, 16);
        _kpi1Val.Location = new Point(18, 38);
        kpi1.Controls.AddRange(new Control[] { _kpi1Title, _kpi1Val });

        var kpi2 = CreateCard(310, 80, 325, 95, BgDark);
        _kpi2Title.Location = new Point(20, 16);
        _kpi2Val.Location = new Point(18, 38);
        kpi2.Controls.AddRange(new Control[] { _kpi2Title, _kpi2Val });

        var kpi3 = CreateCard(653, 80, 242, 95, BgDark);
        _kpi3Title.Location = new Point(20, 16);
        _kpi3Val.Location = new Point(18, 38);
        kpi3.Controls.AddRange(new Control[] { _kpi3Title, _kpi3Val });

        var accountsCard = CreateCard(32, 190, 863, 225);
        var accHeader = new Label
        {
            Text = "Customer Directory",
            Font = new Font("Segoe UI", 11.5f, FontStyle.Bold),
            ForeColor = TextDark,
            AutoSize = false,
            Size = new Size(175, 28),
            Location = new Point(20, 14)
        };

        PositionInput(_searchBox, 200, 10, 275);
        _searchBox.TextChanged += (_, _) => FilterAccounts();

        _freezeBtn.Location = new Point(495, 10);
        _resetPinBtn.Location = new Point(643, 10);
        _deleteAccBtn.Location = new Point(746, 10);

        _freezeBtn.Click += (_, _) => ManageSelectedAccount(acc =>
        {
            _bank.ToggleFreezeAccount(acc.AccountNumber);
            RefreshStaffManagerDashboard();
            string newState = !acc.IsFrozen ? "FROZEN" : "ACTIVE";
            MessageBox.Show($"{acc.Name}'s account (#{acc.AccountNumber}) is now {newState}.", "Account Status Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });

        _resetPinBtn.Click += (_, _) => ManageSelectedAccount(acc =>
        {
            _bank.ResetAccountPin(acc.AccountNumber, "1234");
            MessageBox.Show($"PIN for {acc.Name} (#{acc.AccountNumber}) has been reset to 1234.", "PIN Reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
        });

        _deleteAccBtn.Click += (_, _) => ManageSelectedAccount(acc =>
        {
            var confirm = MessageBox.Show($"Permanently delete {acc.Name}'s account (#{acc.AccountNumber}) and all its transactions?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm == DialogResult.Yes)
            {
                _bank.DeleteAccount(acc.AccountNumber);
                RefreshStaffManagerDashboard();
            }
        });

        StyleGrid(_accountsGrid);
        _accountsGrid.Location = new Point(20, 54);
        _accountsGrid.Size = new Size(821, 155);

        accountsCard.Controls.AddRange(new Control[] { accHeader, _searchBox.Parent!, _freezeBtn, _resetPinBtn, _deleteAccBtn, _accountsGrid });

        var txCard = CreateCard(32, 430, 863, 215);
        var txHeader = new Label { Text = "Master Transaction Audit Log", Font = new Font("Segoe UI", 11.5f, FontStyle.Bold), ForeColor = TextDark, AutoSize = true, Location = new Point(20, 12) };

        StyleGrid(_auditTxGrid);
        _auditTxGrid.Location = new Point(20, 44);
        _auditTxGrid.Size = new Size(821, 155);

        txCard.Controls.AddRange(new Control[] { txHeader, _auditTxGrid });

        _staffMgrPanel.Controls.AddRange(new Control[] { topBar, kpi1, kpi2, kpi3, accountsCard, txCard });
    }

    private void ManageSelectedAccount(Action<AccountInfo> action)
    {
        AccountInfo? selected = null;

        if (_accountsGrid.SelectedRows.Count > 0)
            selected = _accountsGrid.SelectedRows[0].DataBoundItem as AccountInfo;
        else if (_accountsGrid.CurrentRow is not null)
            selected = _accountsGrid.CurrentRow.DataBoundItem as AccountInfo;

        if (selected is null)
        {
            MessageBox.Show("Click on a customer row in the table first.", "No Account Selected", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        action(selected);
    }

    private void RefreshStaffManagerDashboard()
    {
        var allAccounts = _bank.GetAllAccounts();
        var allTxs = _bank.GetAllSystemTransactions();

        // Manager sees Private Vault (Rs 50,00,00,000 + Deposits); Staff sees Salary/Service info
        _kpi1Title.Text = "TOTAL CUSTOMERS";
        _kpi1Val.Text = allAccounts.Count.ToString();

        if (_isManagerMode)
        {
            _kpi2Title.Text = "PRIVATE BANK VAULT RESERVE";
            _kpi2Val.Text = BankService.FormatRupees(_bank.GetTotalVaultAmount());
            _kpi3Title.Text = "SYSTEM TRANSACTIONS";
            _kpi3Val.Text = allTxs.Count.ToString();
        }
        else
        {
            _kpi2Title.Text = "EMPLOYEE SALARY & BONUS";
            _kpi2Val.Text = "₹50,000 / mo";
            _kpi3Title.Text = "YEARS OF SERVICE";
            _kpi3Val.Text = "30 Years";
        }

        // Manager-only controls
        _freezeBtn.Visible = _isManagerMode;
        _resetPinBtn.Visible = _isManagerMode;
        _deleteAccBtn.Visible = _isManagerMode;

        _accountsGrid.DataSource = new BindingList<AccountInfo>(allAccounts);
        if (_accountsGrid.Columns["IsFrozen"] is not null)
            _accountsGrid.Columns["IsFrozen"]!.HeaderText = "Status";

        _auditTxGrid.DataSource = new BindingList<ManagerTransactionRecord>(allTxs);
    }

    private void FilterAccounts()
    {
        string q = _searchBox.Text.Trim().ToLower();
        var all = _bank.GetAllAccounts();
        var filtered = string.IsNullOrEmpty(q)
            ? all
            : all.Where(a => a.Name.ToLower().Contains(q) || a.AccountNumber.Contains(q) || a.Phone.Contains(q)).ToList();
        _accountsGrid.DataSource = new BindingList<AccountInfo>(filtered);
    }

    // --- Helpers ---

    private void VerifyRecipientLive()
    {
        string input = _recipientBox.Text.Trim();
        if (string.IsNullOrEmpty(input))
        {
            _recipientStatusLabel.ForeColor = TextMuted;
            _recipientStatusLabel.Text = "Tip: Type a person's name or 8-digit account #";
            return;
        }

        try
        {
            var match = _bank.ResolveRecipient(input);
            if (match.AccountNumber == _currentAcc)
            {
                _recipientStatusLabel.ForeColor = AccentAmber;
                _recipientStatusLabel.Text = "Warning: That is your own account";
            }
            else if (match.IsFrozen)
            {
                _recipientStatusLabel.ForeColor = Color.Crimson;
                _recipientStatusLabel.Text = $"Blocked: {match.Name}'s account is frozen";
            }
            else
            {
                _recipientStatusLabel.ForeColor = AccentGreen;
                _recipientStatusLabel.Text = $"Verified: {match.Name} ({match.AccountType} • #{match.AccountNumber})";
            }
        }
        catch (Exception ex)
        {
            _recipientStatusLabel.ForeColor = Color.Crimson;
            _recipientStatusLabel.Text = ex.Message;
        }
    }

    private void AddPresetAmount(decimal add)
    {
        decimal.TryParse(_amountBox.Text, out decimal current);
        _amountBox.Text = (current + add).ToString("0.##");
    }

    private static void StyleGrid(DataGridView grid)
    {
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Color.FromArgb(226, 232, 240);
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        grid.ColumnHeadersHeight = 34;
        grid.RowTemplate.Height = 32;
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
        grid.DefaultCellStyle.ForeColor = TextDark;
        grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
        grid.DefaultCellStyle.SelectionForeColor = TextDark;

        grid.DataError += (_, e) => { e.ThrowException = false; };

        grid.CellFormatting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value is null)
                return;

            string colName = grid.Columns[e.ColumnIndex].Name;
            if ((colName == "Amount" || colName == "Balance") && e.Value is decimal dec)
            {
                e.Value = BankService.FormatRupees(dec);
                e.FormattingApplied = true;
            }
            else if (colName == "Type" && e.Value is string type)
            {
                e.CellStyle!.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                e.CellStyle.ForeColor = type is "DEPOSIT" or "TRANSFER_IN" ? AccentGreen : Color.Crimson;
            }
            else if (colName == "IsFrozen" && e.Value is bool frozen)
            {
                e.Value = frozen ? "FROZEN" : "ACTIVE";
                e.CellStyle!.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                e.CellStyle.ForeColor = frozen ? Color.Crimson : AccentGreen;
                e.FormattingApplied = true;
            }
        };
    }

    private static Panel CreateCard(int x, int y, int w, int h, Color? bg = null)
    {
        var panel = new Panel { Location = new Point(x, y), Size = new Size(w, h), BackColor = bg ?? CardWhite };
        panel.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = GetRoundedRect(new Rectangle(0, 0, panel.Width - 1, panel.Height - 1), 16);
            panel.Region = new Region(path);
            if (bg == null)
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawPath(pen, path);
            }
        };
        return panel;
    }

    private static TextBox CreateStyledInput(string placeholder, bool isPin = false)
    {
        var tb = new TextBox
        {
            PlaceholderText = placeholder,
            BorderStyle = BorderStyle.None,
            Font = new Font("Segoe UI", 10f),
            ForeColor = TextDark,
            BackColor = Color.FromArgb(248, 250, 252),
            Location = new Point(10, 8)
        };
        if (isPin)
        {
            tb.PasswordChar = '*';
            tb.MaxLength = 4;
        }
        return tb;
    }

    private static void PositionInput(TextBox tb, int x, int y, int width)
    {
        var wrapper = new Panel { Location = new Point(x, y), Size = new Size(width, 36), BackColor = Color.FromArgb(248, 250, 252) };
        tb.Width = width - 20;
        wrapper.Controls.Add(tb);
        wrapper.Paint += (_, e) =>
        {
            using var pen = new Pen(BorderGray, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, wrapper.Width - 1, wrapper.Height - 1);
        };
    }

    private static Label CreateFieldLabel(string text, int x, int y) => new()
    {
        Text = text,
        Font = new Font("Segoe UI", 9f, FontStyle.Bold),
        ForeColor = TextDark,
        AutoSize = true,
        Location = new Point(x, y)
    };

    private static Button CreatePrimaryButton(string text, Color bg, int x, int y, int width)
    {
        var btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 42),
            BackColor = bg,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        Color hover = ControlPaint.Dark(bg, 0.08f);
        btn.MouseEnter += (_, _) => btn.BackColor = hover;
        btn.MouseLeave += (_, _) => btn.BackColor = bg;
        return btn;
    }

    private static Button CreateActionButton(string text, Color bg, int x, int y, int width)
    {
        var btn = CreatePrimaryButton(text, bg, x, y, width);
        btn.Height = 36;
        btn.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
        return btn;
    }

    private static Button CreatePresetChip(string text, int x, int y)
    {
        var btn = new Button
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(54, 24),
            BackColor = Color.FromArgb(239, 246, 255),
            ForeColor = AccentBlue,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 8f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderColor = Color.FromArgb(191, 219, 254);
        return btn;
    }

    private static GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    // --- Event Logic ---

    private void HandleLogin()
    {
        string acc = _loginAccBox.Text.Trim();
        string pin = _loginPinBox.Text.Trim();

        if (_bank.Authenticate(acc, pin))
        {
            _currentAcc = acc;
            _loginAccBox.Clear();
            _loginPinBox.Clear();
            RefreshDashboard();
            _authPanel.Visible = false;
            _dashboardPanel.Visible = true;
        }
        else
        {
            MessageBox.Show("Invalid Account Number or PIN.", "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void HandleRegister()
    {
        try
        {
            if (!int.TryParse(_regAgeBox.Text.Trim(), out int age))
                throw new ArgumentException("Please enter a valid numeric age.");

            decimal.TryParse(_regDepositBox.Text, out decimal initDep);
            string accType = _regTypeBox.SelectedItem?.ToString() ?? "Saving";

            string newAcc = _bank.CreateAccount(
                _regNameBox.Text,
                age,
                _regPhoneBox.Text,
                accType,
                _regPinBox.Text.Trim(),
                initDep
            );

            MessageBox.Show(
                $"Congrats! Your {accType} Account has been opened.\n\nAccount Number: {newAcc}\nOthers can transfer money to you using your name \"{_regNameBox.Text.Trim()}\" or this account number.",
                "Welcome to NovaBank",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            _loginAccBox.Text = newAcc;
            _regNameBox.Clear();
            _regAgeBox.Clear();
            _regPhoneBox.Clear();
            _regPinBox.Clear();
            _regDepositBox.Clear();
            _loginPinBox.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RunTransaction(Action action)
    {
        try
        {
            action();
            _amountBox.Clear();
            _recipientBox.Clear();
            RefreshDashboard();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Transaction Declined", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void RefreshDashboard()
    {
        var info = _bank.GetAccountInfo(_currentAcc!);
        _avatarLabel.Text = info.Name.Length > 0 ? info.Name[..1].ToUpper() : "U";
        _welcomeLabel.Text = info.Name;
        _accBadgeLabel.Text = info.IsFrozen
            ? $"ACCOUNT FROZEN  |  #{info.AccountNumber}"
            : $"{info.AccountType} Account  |  #{info.AccountNumber}";
        _contactBadgeLabel.Text = $"Age: {info.Age}  |  Phone: {info.Phone}";
        _balanceLabel.Text = BankService.FormatRupees(info.Balance);
        _historyGrid.DataSource = new BindingList<TransactionRecord>(_bank.GetTransactions(_currentAcc!));
    }
}