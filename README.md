# Banking Applications (.NET 10)

**Author:** Yossef Ghozal

C# Fundamentals individual assignment simulating two standalone banking console applications built without custom classes, custom methods, collections, LINQ, or external packages.

## Projects

- **`BankAtm/` — Bank ATM System:** Simulates a single ATM customer session with 3-attempt PIN authentication (`1234`), balance inquiry, cash withdrawal (respecting daily/transaction limits and 200/100 EGP banknote stock), cash deposit, and an end-of-session summary.

- **`SmartLoanManagement/` — Smart Loan Management System:** Processes one loan application per run—validating and normalizing customer data, comparing Flat Interest vs. Reducing Balance plans, assessing financial position & risk level, applying 7 eligibility policies, and printing a full financing report (with a monthly repayment schedule for approved loans).

## Repository Structure

```text
├── BankAtm/
│   ├── BankAtm.csproj
│   └── Program.cs
├── SmartLoanManagement/
│   ├── SmartLoanManagement.csproj
│   └── Program.cs
├── .gitignore
├── LinkedIn.md
└── README.md
```

## How to Run

Run the following commands from the repository root directory.

### Bank ATM System

```bash
dotnet run --project BankAtm/BankAtm.csproj
```

### Smart Loan Management System

```bash
dotnet run --project SmartLoanManagement/SmartLoanManagement.csproj
```