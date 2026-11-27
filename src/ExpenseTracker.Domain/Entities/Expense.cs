namespace ExpenseTracker.Domain.Entities;

public class Expense
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public int Month { get; set; }   // 1-12
    public int Year { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
