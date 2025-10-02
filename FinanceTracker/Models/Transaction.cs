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
    [Required(ErrorMessage = "Amount is required")]
    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    /// <summary>
    /// The date when the transaction occurred
    /// </summary>
    [Required(ErrorMessage = "Date is required")]
    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    public DateTime Date { get; set; } = DateTime.Now;

    /// <summary>
    /// Optional description of the transaction
    /// </summary>
    [StringLength(200, ErrorMessage = "Description cannot be longer than 200 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// ID of the category this transaction belongs to
    /// </summary>
    [Required(ErrorMessage = "Please select a category")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    /// <summary>
    /// ID of the user who owns this transaction
    /// </summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Indicates whether this is an income (true) or expense (false)
    /// </summary>
    [Display(Name = "Transaction Type")]
    public bool IsIncome { get; set; }

    /// <summary>
    /// Navigation property for the category
    /// </summary>
    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    /// <summary>
    /// Navigation property for the user
    /// </summary>
    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }
}
