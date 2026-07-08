using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class DashboardViewModel
    {
        public decimal ThisMonthTotal { get; set; }
        public decimal LastMonthTotal { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AvgExpense { get; set; }
        
        public List<CategoryTotal> CategoryBreakdown { get; set; } = new();
        public List<MonthlyTrend> Last6MonthsTrend { get; set; } = new();
        public List<Expense> RecentExpenses { get; set; } = new();
    }

    public class CategoryTotal
    {
        public string Category { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public double Percentage { get; set; }
    }

    public class MonthlyTrend
    {
        public string Month { get; set; } = string.Empty;
        public decimal Total { get; set; }
    }

    public class ReportViewModel
    {
        public int Year { get; set; }
        public List<MonthlyTrend> MonthlyData { get; set; } = new();
        public List<CategoryTotal> CategoryBreakdown { get; set; } = new();
    }

    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
