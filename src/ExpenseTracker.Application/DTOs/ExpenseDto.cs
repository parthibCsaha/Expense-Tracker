namespace ExpenseTracker.Application.DTOs;

public class ExpenseDto
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }
}
