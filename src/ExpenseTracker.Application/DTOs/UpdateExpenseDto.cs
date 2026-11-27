using System.ComponentModel.DataAnnotations;

namespace ExpenseTracker.Application.DTOs;

public class UpdateExpenseDto
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime Date { get; set; }
}
