namespace PayrollAPI.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; } = "";
        public decimal BasicSalary { get; set; }
        public string DepartmentName { get; set; } = "";
    }

    public class PayrollDetail
    {
        public int DetailId { get; set; }
        public int RunId { get; set; }
        public int EmployeeId { get; set; }
        public string Name { get; set; } = "";
        public decimal BasicSalary { get; set; }
        public int WorkingDays { get; set; }
        public int DaysPresent { get; set; }
        public decimal GrossPay { get; set; }
        public decimal PFDeduction { get; set; }
        public decimal ProfessionalTax { get; set; }
        public decimal NetPay { get; set; }
    }

    public class PayrollRunRequest
    {
        public int Month { get; set; }
        public int Year { get; set; }
    }

    public class PayrollRunSummary
    {
        public int RunId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public List<PayrollDetail> Details { get; set; } = new();
    }
}
