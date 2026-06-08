-- =============================================
-- Stored Procedure: usp_RunPayroll
-- =============================================

USE PayrollDB;
GO

CREATE OR ALTER PROCEDURE usp_RunPayroll
    @Month INT,
    @Year  INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check if payroll already run for this month/year
    IF EXISTS (SELECT 1 FROM PayrollRuns WHERE Month = @Month AND Year = @Year)
    BEGIN
        RAISERROR('Payroll already finalized for this month/year.', 16, 1);
        RETURN;
    END

    -- Create the payroll run entry
    INSERT INTO PayrollRuns (Month, Year, RunDate, IsFinalized)
    VALUES (@Month, @Year, GETDATE(), 1);

    DECLARE @RunId INT = SCOPE_IDENTITY();

    -- Calculate and insert payroll for each employee who has attendance
    INSERT INTO PayrollDetails (RunId, EmployeeId, BasicSalary, WorkingDays, DaysPresent, GrossPay, PFDeduction, ProfessionalTax, NetPay)
    SELECT
        @RunId,
        e.EmployeeId,
        e.BasicSalary,
        a.TotalWorkingDays,
        a.DaysPresent,
        -- Gross Pay = (BasicSalary / TotalWorkingDays) * DaysPresent
        ROUND((e.BasicSalary * 1.0 / a.TotalWorkingDays) * a.DaysPresent, 2)        AS GrossPay,
        -- PF = 12% of BasicSalary
        ROUND(e.BasicSalary * 0.12, 2)                                               AS PFDeduction,
        -- Professional Tax = flat 200
        200.00                                                                        AS ProfessionalTax,
        -- Net Pay = GrossPay - PF - ProfTax
        ROUND((e.BasicSalary * 1.0 / a.TotalWorkingDays) * a.DaysPresent, 2)
            - ROUND(e.BasicSalary * 0.12, 2) - 200.00                               AS NetPay
    FROM Employees e
    INNER JOIN Attendance a ON a.EmployeeId = e.EmployeeId
                            AND a.Month = @Month
                            AND a.Year  = @Year;

    -- Return the run summary
    SELECT @RunId AS RunId, @Month AS Month, @Year AS Year;
END
GO
