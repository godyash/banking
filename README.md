# NovaBank India • Desktop Banking Suite (C# WinForms & SQLite)

A full-featured Windows desktop banking application built in C# (.NET) and SQLite. Supports customer accounts (Saving, Current, Fixed Deposit), transfer-by-name resolution, SHA-256 PIN security, and role-based Employee and Bank Manager portals.

## Key Features
- **Customer Banking Portal:**
  - Open **Saving**, **Current**, or **Fixed Deposit** accounts with automatic 8-digit account number generation.
  - Instant deposits, withdrawals (with overdraft & freeze protection), and quick-amount presets (`+500`, `+1000`, `+5000`).
  - **Transfer by Name or Account #:** Live recipient verification resolves customers by full name or account number.it 
- **Employee Staff Portal (`EW...`):**
  - Role-gated access to employee compensation/service details and read-only customer directory inspection.
- **Bank Manager Control Center (`MG...`):**
  - Inspect the private bank vault reserve (`₹50,00,00,000` base + customer deposits) and total system activity.
  - Search customers by name, phone, or account number, and **Freeze/Unfreeze**, **Reset PIN**, or **Delete** accounts.
  - Full master transaction audit log across all accounts.

## How to Run
```bash
git clone [https://github.com/YOUR_USERNAME/CSharpBankingSystem.git](https://github.com/YOUR_USERNAME/CSharpBankingSystem.git)
cd CSharpBankingSystem
dotnet run