using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.Models;

/// <summary>
/// Represents a transaction category in the finance tracking system
/// </summary>
public class Category
{
    /// <summary>
    /// Unique identifier for the category
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Name of the category (e.g., "Groceries", "Salary", "Utilities")
    /// </summary>
    [Required]
    [StringLength(50)]
    public string Name { get; set; } = null!;

    /// <summary>
    /// ID of the user who owns this category
    /// </summary>
    [Required]
    [ForeignKey(nameof(User))]
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Navigation property to the user who owns this category
    /// </summary>
    public virtual ApplicationUser User { get; set; } = null!;

    /// <summary>
    /// Navigation property for all transactions in this category
    /// </summary>
    public virtual ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
