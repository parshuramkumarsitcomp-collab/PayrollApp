-- =============================================
-- Payroll Module - Database Schema
-- =============================================

CREATE DATABASE PayrollDB;
GO

USE PayrollDB;
GO

-- Departments table
CREATE TABLE Departments (
    DepartmentId   INT PRIMARY KEY IDENTITY(1,1),
    DepartmentName NVARCHAR(100) NOT NULL
);

-- Employees table
CREATE TABLE Employees (
    EmployeeId   INT PRIMARY KEY IDENTITY(1,1),
    Name         NVARCHAR(100) NOT NULL,
    BasicSalary  DECIMAL(10,2) NOT NULL,
    DepartmentId INT NOT NULL,
    FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId)
);

-- Attendance table (one row per employee per month)
CREATE TABLE Attendance (
    AttendanceId   INT PRIMARY KEY IDENTITY(1,1),
    EmployeeId     INT NOT NULL,
    Month          INT NOT NULL CHECK (Month BETWEEN 1 AND 12),
    Year           INT NOT NULL,
    TotalWorkingDays INT NOT NULL,
    DaysPresent    INT NOT NULL,
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
    CONSTRAINT UQ_Attendance UNIQUE (EmployeeId, Month, Year)
);

-- PayrollRun: one run per month/year
CREATE TABLE PayrollRuns (
    RunId       INT PRIMARY KEY IDENTITY(1,1),
    Month       INT NOT NULL CHECK (Month BETWEEN 1 AND 12),
    Year        INT NOT NULL,
    RunDate     DATETIME NOT NULL DEFAULT GETDATE(),
    IsFinalized BIT NOT NULL DEFAULT 1,
    CONSTRAINT UQ_PayrollRun UNIQUE (Month, Year)
);

-- PayrollDetails: one row per employee per run
CREATE TABLE PayrollDetails (
    DetailId        INT PRIMARY KEY IDENTITY(1,1),
    RunId           INT NOT NULL,
    EmployeeId      INT NOT NULL,
    BasicSalary     DECIMAL(10,2) NOT NULL,
    WorkingDays     INT NOT NULL,
    DaysPresent     INT NOT NULL,
    GrossPay        DECIMAL(10,2) NOT NULL,
    PFDeduction     DECIMAL(10,2) NOT NULL,
    ProfessionalTax DECIMAL(10,2) NOT NULL,
    NetPay          DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (RunId) REFERENCES PayrollRuns(RunId),
    FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId)
);
GO
