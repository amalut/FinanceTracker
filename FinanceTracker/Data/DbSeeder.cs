using FinanceTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Data
{
    public static class DbSeeder
    {
        public static async Task SeedCategories(ApplicationDbContext context)
        {
            if (!await context.Categories.AnyAsync())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Salary" },
                    new Category { Name = "Investments" },
                    new Category { Name = "Freelance" },
                    new Category { Name = "Groceries" },
                    new Category { Name = "Transportation" },
                    new Category { Name = "Utilities" },
                    new Category { Name = "Rent/Mortgage" },
                    new Category { Name = "Entertainment" },
                    new Category { Name = "Healthcare" },
                    new Category { Name = "Education" },
                    new Category { Name = "Shopping" },
                    new Category { Name = "Dining Out" },
                    new Category { Name = "Insurance" },
                    new Category { Name = "Savings" },
                    new Category { Name = "Other Income" },
                    new Category { Name = "Other Expense" }
                };

                await context.Categories.AddRangeAsync(categories);
                await context.SaveChangesAsync();
            }
        }
    }
}
