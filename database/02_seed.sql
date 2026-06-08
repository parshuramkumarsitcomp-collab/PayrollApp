-- =============================================
-- Seed Data
-- =============================================

USE PayrollDB;
GO

-- Departments
INSERT INTO Departments (DepartmentName) VALUES ('Engineering');
INSERT INTO Departments (DepartmentName) VALUES ('Human Resources');

-- Employees
INSERT INTO Employees (Name, BasicSalary, DepartmentId) VALUES ('Ravi Sharma',    30000, 1);
INSERT INTO Employees (Name, BasicSalary, DepartmentId) VALUES ('Priya Patel',    25000, 1);
INSERT INTO Employees (Name, BasicSalary, DepartmentId) VALUES ('Amit Joshi',     22000, 2);
INSERT INTO Employees (Name, BasicSalary, DepartmentId) VALUES ('Sneha Kulkarni', 28000, 1);
INSERT INTO Employees (Name, BasicSalary, DepartmentId) VALUES ('Rohit Desai',    20000, 2);

-- Attendance for current month (June 2025)
-- Change Month/Year if needed
INSERT INTO Attendance (EmployeeId, Month, Year, TotalWorkingDays, DaysPresent) VALUES (1, 6, 2025, 26, 24);
INSERT INTO Attendance (EmployeeId, Month, Year, TotalWorkingDays, DaysPresent) VALUES (2, 6, 2025, 26, 26);
INSERT INTO Attendance (EmployeeId, Month, Year, TotalWorkingDays, DaysPresent) VALUES (3, 6, 2025, 26, 20);
INSERT INTO Attendance (EmployeeId, Month, Year, TotalWorkingDays, DaysPresent) VALUES (4, 6, 2025, 26, 22);
INSERT INTO Attendance (EmployeeId, Month, Year, TotalWorkingDays, DaysPresent) VALUES (5, 6, 2025, 26, 18);
GO
