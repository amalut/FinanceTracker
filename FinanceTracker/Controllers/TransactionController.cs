using FinanceTracker.Data;
using FinanceTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FinanceTracker.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public TransactionController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Transaction
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var transactions = await _context.Transactions
                .Include(t => t.Category)
                .Where(t => t.UserId == user.Id)  // Only get transactions for current user
                .OrderByDescending(t => t.Date)
                .ToListAsync();

            // Calculate totals for the user
            ViewBag.TotalIncome = transactions.Where(t => t.IsIncome).Sum(t => t.Amount);
            ViewBag.TotalExpense = transactions.Where(t => !t.IsIncome).Sum(t => t.Amount);
            ViewBag.Balance = ViewBag.TotalIncome - ViewBag.TotalExpense;

            return View(transactions);
        }

        // GET: Transaction/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var transaction = await _context.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // GET: Transaction/Create
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories.OrderBy(c => c.Name).ToListAsync();
            if (!categories.Any())
            {
                // If no categories exist, create them
                var defaultCategories = new List<Category>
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
                _context.Categories.AddRange(defaultCategories);
                await _context.SaveChangesAsync();
                categories = defaultCategories;
            }
            ViewData["CategoryId"] = new SelectList(categories, "Id", "Name");
            return View();
        }

        // POST: Transaction/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Amount,Date,Description,CategoryId,IsIncome")] Transaction transaction)
        {
            ModelState.Remove("User");
            ModelState.Remove("Category");
            ModelState.Remove("UserId");
            
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            transaction.UserId = user.Id;

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(transaction);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error saving the transaction: " + ex.Message);
                }
            }
            else
            {
                foreach (var modelError in ModelState.Values.SelectMany(v => v.Errors))
                {
                    ModelState.AddModelError("", modelError.ErrorMessage);
                }
            }

            // If we get this far, something failed, redisplay form
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // GET: Transaction/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);

            if (transaction == null)
            {
                return NotFound();
            }

            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // POST: Transaction/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Amount,Date,Description,CategoryId,IsIncome")] Transaction transaction)
        {
            ModelState.Remove("User");
            ModelState.Remove("Category");
            ModelState.Remove("UserId");

            if (id != transaction.Id)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Set the UserId before validation
            transaction.UserId = user.Id;

            if (ModelState.IsValid)
            {
                try
                {
                    var existingTransaction = await _context.Transactions
                        .AsNoTracking()
                        .FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);

                    if (existingTransaction == null)
                    {
                        return NotFound();
                    }

                    _context.Update(transaction);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error updating the transaction: " + ex.Message);
                }
            }

            // If we got this far, something failed
            ViewData["CategoryId"] = new SelectList(await _context.Categories.ToListAsync(), "Id", "Name", transaction.CategoryId);
            return View(transaction);
        }

        // GET: Transaction/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var user = await _userManager.GetUserAsync(User);
            var transaction = await _context.Transactions
                .Include(t => t.Category)
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == user.Id);

            if (transaction == null)
            {
                return NotFound();
            }

            return View(transaction);
        }

        // POST: Transaction/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var transaction = await _context.Transactions
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == user.Id);

            if (transaction != null)
            {
                _context.Transactions.Remove(transaction);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> TransactionExists(int id, string userId)
        {
            return await _context.Transactions.AnyAsync(e => e.Id == id && e.UserId == userId);
        }
    }
}
