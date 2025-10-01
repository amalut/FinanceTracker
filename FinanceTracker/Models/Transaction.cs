using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinanceTracker.Models;

/// <summary>
/// Represents a financial transaction in the system
/// </summary>
public class Transaction
{
    /// <summary>
    /// Unique identifier for the transaction
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// The monetary amount of the transaction
    /// </summary>
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    /// <summary>
    /// The date when the transaction occurred
    /// </summary>
    [Required]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; } = DateTime.Now;

    /// <summary>
    /// Optional description of the transaction
    /// </summary>
    [StringLength(200)]
    public string? Description { get; set; }

    /// <summary>
    /// ID of the category this transaction belongs to
    /// </summary>
    [Required]
    public int CategoryId { get; set; }

    /// <summary>
    /// Navigation property for the category
    /// </summary>
    public virtual Category Category { get; set; } = null!;

    /// <summary>
    /// ID of the user who owns this transaction
    /// </summary>
    [Required]
    public string UserId { get; set; } = null!;

    /// <summary>
    /// Navigation property for the user
    /// </summary>
    public virtual ApplicationUser User { get; set; } = null!;
    
    /// <summary>
    /// Indicates whether this is an income (true) or expense (false)
    /// </summary>
    public bool IsIncome { get; set; }
}
