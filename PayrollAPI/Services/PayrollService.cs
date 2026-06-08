using Dapper;
using Microsoft.Data.SqlClient;
using PayrollAPI.Models;

namespace PayrollAPI.Services
{
    public class PayrollService
    {
        private readonly string _connectionString;

        public PayrollService(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default")!;
        }

        private SqlConnection GetConnection() => new SqlConnection(_connectionString);

        // ── Employees ──────────────────────────────────────────────────────────

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            using var conn = GetConnection();
            var sql = @"
                SELECT e.EmployeeId, e.Name, e.BasicSalary, d.DepartmentName
                FROM Employees e
                INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
                ORDER BY e.Name";
            var result = await conn.QueryAsync<Employee>(sql);
            return result.ToList();
        }

        // ── Payroll Run ────────────────────────────────────────────────────────

        public async Task<bool> PayrollAlreadyExistsAsync(int month, int year)
        {
            using var conn = GetConnection();
            var count = await conn.ExecuteScalarAsync<int>(
                "SELECT COUNT(1) FROM PayrollRuns WHERE Month = @Month AND Year = @Year",
                new { Month = month, Year = year });
            return count > 0;
        }

        public async Task<PayrollRunSummary> RunPayrollAsync(int month, int year)
        {
            using var conn = GetConnection();

            // Call the stored procedure
            await conn.ExecuteAsync(
                "usp_RunPayroll",
                new { Month = month, Year = year },
                commandType: System.Data.CommandType.StoredProcedure);

            // Fetch and return the saved results
            return await GetPayrollAsync(month, year)
                   ?? throw new Exception("Payroll run failed unexpectedly.");
        }

        public async Task<PayrollRunSummary?> GetPayrollAsync(int month, int year)
        {
            using var conn = GetConnection();

            var run = await conn.QueryFirstOrDefaultAsync<dynamic>(
                "SELECT RunId, Month, Year FROM PayrollRuns WHERE Month = @Month AND Year = @Year",
                new { Month = month, Year = year });

            if (run == null) return null;

            var details = await GetDetailsByRunIdAsync(conn, (int)run.RunId);

            return new PayrollRunSummary
            {
                RunId   = (int)run.RunId,
                Month   = (int)run.Month,
                Year    = (int)run.Year,
                Details = details
            };
        }

        public async Task<PayrollDetail?> GetSlipAsync(int runId, int employeeId)
        {
            using var conn = GetConnection();
            var sql = @"
                SELECT pd.*, e.Name
                FROM PayrollDetails pd
                INNER JOIN Employees e ON e.EmployeeId = pd.EmployeeId
                WHERE pd.RunId = @RunId AND pd.EmployeeId = @EmployeeId";
            return await conn.QueryFirstOrDefaultAsync<PayrollDetail>(
                sql, new { RunId = runId, EmployeeId = employeeId });
        }

        // ── Private helper ─────────────────────────────────────────────────────

        private async Task<List<PayrollDetail>> GetDetailsByRunIdAsync(SqlConnection conn, int runId)
        {
            var sql = @"
                SELECT pd.*, e.Name
                FROM PayrollDetails pd
                INNER JOIN Employees e ON e.EmployeeId = pd.EmployeeId
                WHERE pd.RunId = @RunId
                ORDER BY e.Name";
            var result = await conn.QueryAsync<PayrollDetail>(sql, new { RunId = runId });
            return result.ToList();
        }
    }
}
