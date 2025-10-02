using FinanceTracker.Data;
using FinanceTracker.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Configure Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Password settings
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;

    // Lockout settings
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    // User settings
    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedAccount = false; // Set to true if email confirmation is implemented
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Configure cookie settings
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.ExpireTimeSpan = TimeSpan.FromDays(14);
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.SlidingExpiration = true;
    // Add this line to handle authentication failures
    options.Events.OnRedirectToLogin = context =>
    {
        if (context.Request.Path.StartsWithSegments("/Transaction") && !context.HttpContext.User.Identity.IsAuthenticated)
        {
            context.Response.Redirect("/Account/Login");
        }
        return Task.CompletedTask;
    };
});

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Ensure database and tables are created
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.EnsureCreated();
        
        // Clear existing categories (if any) and reseed
        if (context.Categories.Any())
        {
            context.Categories.RemoveRange(context.Categories);
            context.SaveChanges();
        }
        
        // Add default categories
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
        context.Categories.AddRange(defaultCategories);
        context.SaveChanges();
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

// Add a custom route for Transaction
app.MapControllerRoute(
    name: "transaction",
    pattern: "Transaction/{action=Index}/{id?}",
    defaults: new { controller = "Transaction" });

app.Run();