using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [Range(0.01, 1000000, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; } = "Other";

        [Required]
        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(250)]
        public string? Note { get; set; }
    }

    public static class Categories
    {
        public static readonly string[] List = { "Food", "Travel", "Shopping", "Entertainment", "Health", "Education", "Utilities", "Housing", "Other" };
        
        public static string GetIcon(string category) => category switch
        {
            "Food" => "fa-utensils",
            "Travel" => "fa-plane",
            "Shopping" => "fa-shopping-bag",
            "Entertainment" => "fa-film",
            "Health" => "fa-heartbeat",
            "Education" => "fa-graduation-cap",
            "Utilities" => "fa-bolt",
            "Housing" => "fa-house",
            _ => "fa-box"
        };

        public static string GetColor(string category) => category switch
        {
            "Food" => "#E53E3E",
            "Travel" => "#276749",
            "Shopping" => "#B45309",
            "Entertainment" => "#6D28D9",
            "Health" => "#0F766E",
            "Education" => "#1D4ED8",
            "Utilities" => "#C2410C",
            "Housing" => "#9D174D",
            _ => "#334155"
        };
        
        public static string GetClass(string category) => category.ToLower() switch
        {
            "food" => "cat-food",
            "travel" => "cat-travel",
            "shopping" => "cat-shopping",
            "entertainment" => "cat-entertainment",
            "health" => "cat-health",
            "education" => "cat-education",
            "utilities" => "cat-utilities",
            "housing" => "cat-housing",
            _ => "cat-transport"
        };
    }
}
