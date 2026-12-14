using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace CSharpBankingSystem;

public record AccountInfo(
    string AccountNumber,
    string Name,
    int Age,
    string Phone,
    string AccountType,
    decimal Balance,
    bool IsFrozen = false
);

public record TransactionRecord(string Timestamp, string Type, decimal Amount, string Details);

public record ManagerTransactionRecord(
    int Id,
    string AccountNumber,
    string AccountHolder,
    string Timestamp,
    string Type,
    decimal Amount,
    string Details
);

public class BankService
{
    private readonly string _connectionString;
    private const decimal BaseVaultReserve = 500_000_000m; // Rs 50,00,00,000 base vault
    public static readonly CultureInfo InrCulture = new("en-IN");

    public BankService(string dbPath = "bank.db")
    {
        _connectionString = $"Data Source={dbPath}";
        InitializeDatabase();
    }

    public static string FormatRupees(decimal amount) => amount.ToString("C", InrCulture);

    private void InitializeDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Accounts (
                AccountNumber TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                Age INTEGER NOT NULL DEFAULT 18,
                Phone TEXT NOT NULL DEFAULT '',
                AccountType TEXT NOT NULL DEFAULT 'Saving',
                PinHash TEXT NOT NULL,
                Balance REAL NOT NULL DEFAULT 0.0,
                IsFrozen INTEGER NOT NULL DEFAULT 0
            );

            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                AccountNumber TEXT NOT NULL,
                Type TEXT NOT NULL,
                Amount REAL NOT NULL,
                Timestamp TEXT NOT NULL,
                Details TEXT,
                FOREIGN KEY (AccountNumber) REFERENCES Accounts (AccountNumber)
            );
            """;
        command.ExecuteNonQuery();

        // Safely add new columns if upgrading an existing bank.db
        string[] migrations =
        {
            "ALTER TABLE Accounts ADD COLUMN Age INTEGER NOT NULL DEFAULT 18;",
            "ALTER TABLE Accounts ADD COLUMN Phone TEXT NOT NULL DEFAULT '';",
            "ALTER TABLE Accounts ADD COLUMN AccountType TEXT NOT NULL DEFAULT 'Saving';",
            "ALTER TABLE Accounts ADD COLUMN IsFrozen INTEGER NOT NULL DEFAULT 0;"
        };

        foreach (var sql in migrations)
        {
            try
            {
                using var alterCmd = connection.CreateCommand();
                alterCmd.CommandText = sql;
                alterCmd.ExecuteNonQuery();
            }
            catch
            {
                // Column already exists
            }
        }
    }

    // Staff password starts with EW (e.g., EW1234), Manager starts with MG (e.g., MG1234)
    public static bool AuthenticateStaff(string password) =>
        password.Trim().Length >= 2 && password.Trim().StartsWith("EW", StringComparison.OrdinalIgnoreCase);

    public static bool AuthenticateManager(string password) =>
        password.Trim().Length >= 2 && password.Trim().StartsWith("MG", StringComparison.OrdinalIgnoreCase);

    private static string HashPin(string pin)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(pin));
        return Convert.ToHexString(bytes);
    }

    private string GenerateAccountNumber(SqliteConnection connection)
    {
        while (true)
        {
            string accNum = Random.Shared.Next(10000000, 99999999).ToString();
            using var cmd = connection.CreateCommand();
            cmd.CommandText = "SELECT 1 FROM Accounts WHERE AccountNumber = @acc";
            cmd.Parameters.AddWithValue("@acc", accNum);

            if (cmd.ExecuteScalar() is null)
                return accNum;
        }
    }

    private static void LogTransaction(SqliteConnection connection, SqliteTransaction tx, string accNum, string type, decimal amount, string details)
    {
        using var cmd = connection.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = """
            INSERT INTO Transactions (AccountNumber, Type, Amount, Timestamp, Details)
            VALUES (@acc, @type, @amt, @ts, @details)
            """;
        cmd.Parameters.AddWithValue("@acc", accNum);
        cmd.Parameters.AddWithValue("@type", type);
        cmd.Parameters.AddWithValue("@amt", (double)amount);
        cmd.Parameters.AddWithValue("@ts", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        cmd.Parameters.AddWithValue("@details", details);
        cmd.ExecuteNonQuery();
    }

    public string CreateAccount(string name, int age, string phone, string accountType, string pin, decimal initialDeposit = 0m)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Account holder name is required.");
        if (age < 10 || age > 120)
            throw new ArgumentException("Please enter a valid age (10 - 120).");
        if (string.IsNullOrWhiteSpace(phone) || phone.Trim().Length < 7)
            throw new ArgumentException("Please enter a valid registered phone number.");
        if (pin.Length != 4 || !pin.All(char.IsDigit))
            throw new ArgumentException("PIN must be a 4-digit number.");
        if (initialDeposit < 0)
            throw new ArgumentException("Initial deposit cannot be negative.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        string accNum = GenerateAccountNumber(connection);
        string pinHash = HashPin(pin);

        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = """
            INSERT INTO Accounts (AccountNumber, Name, Age, Phone, AccountType, PinHash, Balance, IsFrozen)
            VALUES (@acc, @name, @age, @phone, @type, @pin, @bal, 0)
            """;
        cmd.Parameters.AddWithValue("@acc", accNum);
        cmd.Parameters.AddWithValue("@name", name.Trim());
        cmd.Parameters.AddWithValue("@age", age);
        cmd.Parameters.AddWithValue("@phone", phone.Trim());
        cmd.Parameters.AddWithValue("@type", accountType);
        cmd.Parameters.AddWithValue("@pin", pinHash);
        cmd.Parameters.AddWithValue("@bal", (double)initialDeposit);
        cmd.ExecuteNonQuery();

        if (initialDeposit > 0)
            LogTransaction(connection, transaction, accNum, "DEPOSIT", initialDeposit, $"Initial {accountType} deposit");

        transaction.Commit();
        return accNum;
    }

    public bool Authenticate(string accNum, string pin)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT PinHash FROM Accounts WHERE AccountNumber = @acc";
        cmd.Parameters.AddWithValue("@acc", accNum);

        var result = cmd.ExecuteScalar() as string;
        return result is not null && result == HashPin(pin);
    }

    public AccountInfo GetAccountInfo(string accNum)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT AccountNumber, Name, Age, Phone, AccountType, Balance, IsFrozen FROM Accounts WHERE AccountNumber = @acc";
        cmd.Parameters.AddWithValue("@acc", accNum);

        using var reader = cmd.ExecuteReader();
        if (!reader.Read())
            throw new InvalidOperationException("Account not found.");

        return new AccountInfo(
            reader.GetString(0),
            reader.GetString(1),
            reader.GetInt32(2),
            reader.GetString(3),
            reader.GetString(4),
            (decimal)reader.GetDouble(5),
            reader.GetInt32(6) == 1
        );
    }

    public List<AccountInfo> GetAllAccounts()
    {
        var list = new List<AccountInfo>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = "SELECT AccountNumber, Name, Age, Phone, AccountType, Balance, IsFrozen FROM Accounts ORDER BY Name ASC";

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new AccountInfo(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetInt32(2),
                reader.GetString(3),
                reader.GetString(4),
                (decimal)reader.GetDouble(5),
                reader.GetInt32(6) == 1
            ));
        }
        return list;
    }

    public decimal GetTotalVaultAmount() =>
        BaseVaultReserve + GetAllAccounts().Sum(a => a.Balance);

    public AccountInfo ResolveRecipient(string nameOrAccNum)
    {
        string query = nameOrAccNum.Trim();
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Enter a recipient name or account number.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using (var accCmd = connection.CreateCommand())
        {
            accCmd.CommandText = "SELECT AccountNumber, Name, Age, Phone, AccountType, Balance, IsFrozen FROM Accounts WHERE AccountNumber = @q";
            accCmd.Parameters.AddWithValue("@q", query);
            using var reader = accCmd.ExecuteReader();
            if (reader.Read())
            {
                return new AccountInfo(
                    reader.GetString(0), reader.GetString(1), reader.GetInt32(2),
                    reader.GetString(3), reader.GetString(4), (decimal)reader.GetDouble(5), reader.GetInt32(6) == 1
                );
            }
        }

        using (var nameCmd = connection.CreateCommand())
        {
            nameCmd.CommandText = "SELECT AccountNumber, Name, Age, Phone, AccountType, Balance, IsFrozen FROM Accounts WHERE LOWER(Name) = LOWER(@q)";
            nameCmd.Parameters.AddWithValue("@q", query);
            using var reader = nameCmd.ExecuteReader();
            var matches = new List<AccountInfo>();
            while (reader.Read())
            {
                matches.Add(new AccountInfo(
                    reader.GetString(0), reader.GetString(1), reader.GetInt32(2),
                    reader.GetString(3), reader.GetString(4), (decimal)reader.GetDouble(5), reader.GetInt32(6) == 1
                ));
            }

            if (matches.Count == 1)
                return matches[0];
            if (matches.Count > 1)
                throw new InvalidOperationException($"Multiple accounts found named '{query}'. Please use their 8-digit Account Number.");
        }

        throw new InvalidOperationException($"No account found matching '{query}'.");
    }

    public void Deposit(string accNum, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.");

        var info = GetAccountInfo(accNum);
        if (info.IsFrozen)
            throw new InvalidOperationException("This account is frozen by the Bank Manager.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = "UPDATE Accounts SET Balance = Balance + @amt WHERE AccountNumber = @acc";
        cmd.Parameters.AddWithValue("@amt", (double)amount);
        cmd.Parameters.AddWithValue("@acc", accNum);
        cmd.ExecuteNonQuery();

        LogTransaction(connection, transaction, accNum, "DEPOSIT", amount, $"{info.AccountType} cash deposit");
        transaction.Commit();
    }

    public void Withdraw(string accNum, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.");

        var info = GetAccountInfo(accNum);
        if (info.IsFrozen)
            throw new InvalidOperationException("This account is frozen by the Bank Manager.");
        if (info.Balance < amount)
            throw new InvalidOperationException("Insufficient funds.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using var cmd = connection.CreateCommand();
        cmd.Transaction = transaction;
        cmd.CommandText = "UPDATE Accounts SET Balance = Balance - @amt WHERE AccountNumber = @acc";
        cmd.Parameters.AddWithValue("@amt", (double)amount);
        cmd.Parameters.AddWithValue("@acc", accNum);
        cmd.ExecuteNonQuery();

        LogTransaction(connection, transaction, accNum, "WITHDRAWAL", amount, $"{info.AccountType} cash withdrawal");
        transaction.Commit();
    }

    public void Transfer(string fromAcc, string toAcc, decimal amount)
    {
        if (fromAcc == toAcc)
            throw new ArgumentException("Cannot transfer to the same account.");
        if (amount <= 0)
            throw new ArgumentException("Transfer amount must be positive.");

        var sender = GetAccountInfo(fromAcc);
        var recipient = GetAccountInfo(toAcc);

        if (sender.IsFrozen)
            throw new InvalidOperationException("Your account is frozen by the Bank Manager.");
        if (recipient.IsFrozen)
            throw new InvalidOperationException($"Recipient account ({recipient.Name}) is currently frozen.");
        if (sender.Balance < amount)
            throw new InvalidOperationException("Insufficient funds.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var transaction = connection.BeginTransaction();

        using (var debitCmd = connection.CreateCommand())
        {
            debitCmd.Transaction = transaction;
            debitCmd.CommandText = "UPDATE Accounts SET Balance = Balance - @amt WHERE AccountNumber = @acc";
            debitCmd.Parameters.AddWithValue("@amt", (double)amount);
            debitCmd.Parameters.AddWithValue("@acc", fromAcc);
            debitCmd.ExecuteNonQuery();
        }

        using (var creditCmd = connection.CreateCommand())
        {
            creditCmd.Transaction = transaction;
            creditCmd.CommandText = "UPDATE Accounts SET Balance = Balance + @amt WHERE AccountNumber = @acc";
            creditCmd.Parameters.AddWithValue("@amt", (double)amount);
            creditCmd.Parameters.AddWithValue("@acc", toAcc);
            creditCmd.ExecuteNonQuery();
        }

        LogTransaction(connection, transaction, fromAcc, "TRANSFER_OUT", amount, $"To {recipient.Name} ({toAcc})");
        LogTransaction(connection, transaction, toAcc, "TRANSFER_IN", amount, $"From {sender.Name} ({fromAcc})");
        transaction.Commit();
    }

    public List<TransactionRecord> GetTransactions(string accNum)
    {
        var list = new List<TransactionRecord>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT Timestamp, Type, Amount, Details
            FROM Transactions
            WHERE AccountNumber = @acc
            ORDER BY Id DESC
            """;
        cmd.Parameters.AddWithValue("@acc", accNum);

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TransactionRecord(
                reader.GetString(0),
                reader.GetString(1),
                (decimal)reader.GetDouble(2),
                reader.IsDBNull(3) ? "" : reader.GetString(3)
            ));
        }
        return list;
    }

    public List<ManagerTransactionRecord> GetAllSystemTransactions()
    {
        var list = new List<ManagerTransactionRecord>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var cmd = connection.CreateCommand();
        cmd.CommandText = """
            SELECT t.Id, t.AccountNumber, COALESCE(a.Name, 'Deleted Account'), t.Timestamp, t.Type, t.Amount, t.Details
            FROM Transactions t
            LEFT JOIN Accounts a ON t.AccountNumber = a.AccountNumber
            ORDER BY t.Id DESC
            """;

        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new ManagerTransactionRecord(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                (decimal)reader.GetDouble(5),
                reader.IsDBNull(6) ? "" : reader.GetString(6)
            ));
        }
        return list;
    }

    public void ToggleFreezeAccount(string accNum)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Accounts SET IsFrozen = CASE WHEN IsFrozen = 1 THEN 0 ELSE 1 END WHERE AccountNumber = @acc";
        cmd.Parameters.AddWithValue("@acc", accNum);
        cmd.ExecuteNonQuery();
    }

    public void ResetAccountPin(string accNum, string newPin)
    {
        if (newPin.Length != 4 || !newPin.All(char.IsDigit))
            throw new ArgumentException("New PIN must be a 4-digit number.");

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var cmd = connection.CreateCommand();
        cmd.CommandText = "UPDATE Accounts SET PinHash = @pin WHERE AccountNumber = @acc";
        cmd.Parameters.AddWithValue("@pin", HashPin(newPin));
        cmd.Parameters.AddWithValue("@acc", accNum);
        cmd.ExecuteNonQuery();
    }

    public void DeleteAccount(string accNum)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        using var tx = connection.BeginTransaction();

        using (var delTx = connection.CreateCommand())
        {
            delTx.Transaction = tx;
            delTx.CommandText = "DELETE FROM Transactions WHERE AccountNumber = @acc";
            delTx.Parameters.AddWithValue("@acc", accNum);
            delTx.ExecuteNonQuery();
        }

        using (var delAcc = connection.CreateCommand())
        {
            delAcc.Transaction = tx;
            delAcc.CommandText = "DELETE FROM Accounts WHERE AccountNumber = @acc";
            delAcc.Parameters.AddWithValue("@acc", accNum);
            delAcc.ExecuteNonQuery();
        }

        tx.Commit();
    }
}