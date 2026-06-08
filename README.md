# Payroll Run Module

A simple payroll system to replace the Excel-based monthly payroll process. Built with ASP.NET Core, Dapper, SQL Server, and plain HTML/JS.

---

## What This Does

HR can open a webpage, select a month and year, click "Run Payroll" and instantly see every employee's salary breakdown — gross pay, PF deduction, professional tax, and net pay. Each employee also has a printable payslip.

---

## What You Need Before Starting

Make sure these are installed on your machine:

- **SQL Server Express** — to store the data
- **.NET 8 SDK** — to run the backend API
- **Visual Studio Code** — to open and run the project

To check if they are installed, open CMD and run:
```
dotnet --version
sqlcmd -?
```

---

## How to Run This Project (Step by Step)

### Step 1 — Set Up the Database

Open CMD and run these 3 commands one by one:

```bash
sqlcmd -S YOUR_SERVER_NAME -E -No -i "path\to\database\01_schema.sql"
sqlcmd -S YOUR_SERVER_NAME -E -No -i "path\to\database\02_seed.sql"
sqlcmd -S YOUR_SERVER_NAME -E -No -i "path\to\database\03_stored_procedure.sql"
```

Replace `YOUR_SERVER_NAME` with your actual SQL Server name.  
To find your server name, run this in CMD:
```bash
sqlcmd -S . -E -Q "SELECT @@SERVERNAME"
```

Each command should say:
```
Changed database context to 'PayrollDB'.
```

That means it worked ✅

---

### Step 2 — Update the Connection String

Open `PayrollAPI/appsettings.json` and update the server name:

```json
{
  "ConnectionStrings": {
    "Default": "Server=YOUR_SERVER_NAME;Database=PayrollDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Just replace `YOUR_SERVER_NAME` with your SQL Server name from Step 1.

---

### Step 3 — Run the API

Open VS Code terminal (Ctrl + `) and type:

```bash
cd PayrollAPI
dotnet restore
dotnet run
```

You should see:
```
Now listening on: http://localhost:5000
```

Keep this terminal open. The API needs to stay running.

---

### Step 4 — Open the Frontend

Go to the `frontend` folder and double click `index.html`.  
It will open in your browser — no extra setup needed.

---

### Step 5 — Try It Out

1. Select a month and year (e.g. June 2025)
2. Click **Run Payroll**
3. You will see a table with all employees and their salary details
4. Click **View** on any employee to see their individual payslip
5. The payslip has a Print button if you need a hard copy
6. If you try to run the same month again, it will say "already finalized" — this is by design

---

## Salary Calculation Formula

| Component | Formula |
|---|---|
| Gross Pay | (Basic Salary ÷ Total Working Days) × Days Present |
| PF Deduction | 12% of Basic Salary |
| Professional Tax | Flat ₹200 per month |
| Net Pay | Gross Pay − PF − Professional Tax |

Example: Ravi Sharma, Basic ₹30,000, 26 working days, 24 days present  
→ Gross = ₹27,692 | PF = ₹3,600 | Prof Tax = ₹200 | **Net = ₹23,892**

---

## API Endpoints

| Method | URL | What it does |
|---|---|---|
| GET | `/api/employees` | Get all employees |
| POST | `/api/payroll/run` | Run payroll for a month |
| GET | `/api/payroll/{month}/{year}` | View payroll results |
| GET | `/api/payroll/{runId}/slip/{employeeId}` | Get one employee's payslip |

---

## Assumptions I Made

- Professional Tax is flat ₹200 for everyone, every month — as per the brief
- PF is calculated on Basic Salary, not Gross Pay
- If an employee has no attendance record for a month, they are simply skipped — no error, no zero entry
- Once a payroll run is saved, it cannot be changed or deleted — this is intentional
- CORS is open to all origins because the frontend is a plain HTML file opened directly in browser

---

## What I Would Add With More Time

- **Login system** — right now anyone can run payroll, ideally only HR should be able to
- **Edit attendance from the UI** — currently attendance is only added via seed data
- **Export to PDF or Excel** — so HR can save or print the full payroll report
- **Pagination** on the payroll results for companies with many employees
- **Unit tests** for the salary calculation logic

