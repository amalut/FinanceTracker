using Microsoft.AspNetCore.Identity;

namespace FinanceTracker.Models;

/// <summary>
/// Represents a user in the finance tracking system, extending ASP.NET Identity's base user class
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// The full name of the user
    /// </summary>
    public string FullName { get; set; }

    /// <summary>
    /// Navigation property for all categories owned by this user
    /// </summary>
    public virtual ICollection<Category> Categories { get; set; }

    /// <summary>
    /// Navigation property for all transactions created by this user
    /// </summary>
    public virtual ICollection<Transaction> Transactions { get; set; }
}
