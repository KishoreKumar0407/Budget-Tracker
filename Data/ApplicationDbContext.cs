using Microsoft.EntityFrameworkCore;
using ExpenseTracker.Models;

namespace ExpenseTracker.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Expense> Expenses { get; set; }
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed User Data
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Email = "admin@spendly.com", Password = "Admin123", Name = "Kishore Kumar" }
            );

            // Seed Data
            var now = DateTime.Now;
            modelBuilder.Entity<Expense>().HasData(
                new Expense { Id = 1, Title = "Grocery Store", Amount = 120.50m, Category = "Food", Date = now.AddDays(-2) },
                new Expense { Id = 2, Title = "Fuel", Amount = 45.00m, Category = "Transport", Date = now.AddDays(-5) },
                new Expense { Id = 3, Title = "Netflix", Amount = 15.99m, Category = "Entertainment", Date = now.AddDays(-10) },
                new Expense { Id = 4, Title = "Amazon Shopping", Amount = 89.90m, Category = "Shopping", Date = now.AddDays(-15) },
                new Expense { Id = 5, Title = "Electricity Bill", Amount = 150.00m, Category = "Bills", Date = now.AddDays(-20) },
                new Expense { Id = 6, Title = "Restaurant", Amount = 65.00m, Category = "Food", Date = now.AddMonths(-1).AddDays(5) },
                new Expense { Id = 7, Title = "Bus Pass", Amount = 50.00m, Category = "Transport", Date = now.AddMonths(-1).AddDays(10) },
                new Expense { Id = 8, Title = "Cinema", Amount = 30.00m, Category = "Entertainment", Date = now.AddMonths(-1).AddDays(-5) },
                new Expense { Id = 9, Title = "New Shoes", Amount = 120.00m, Category = "Shopping", Date = now.AddMonths(-2).AddDays(10) },
                new Expense { Id = 10, Title = "Internet", Amount = 60.00m, Category = "Bills", Date = now.AddMonths(-2).AddDays(-10) },
                new Expense { Id = 11, Title = "Doctor Visit", Amount = 100.00m, Category = "Health", Date = now.AddMonths(-3).AddDays(2) },
                new Expense { Id = 12, Title = "Gym Membership", Amount = 40.00m, Category = "Health", Date = now.AddMonths(-3).AddDays(-5) },
                new Expense { Id = 13, Title = "Coffee Shop", Amount = 5.50m, Category = "Food", Date = now.AddDays(-1) },
                new Expense { Id = 14, Title = "Train Ticket", Amount = 25.00m, Category = "Transport", Date = now.AddDays(-3) },
                new Expense { Id = 15, Title = "Pharmacy", Amount = 12.00m, Category = "Health", Date = now.AddDays(-8) }
            );
        }
    }
}
