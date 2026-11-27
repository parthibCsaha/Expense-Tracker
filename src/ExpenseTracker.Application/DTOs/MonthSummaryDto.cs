namespace ExpenseTracker.Application.DTOs;

public class MonthSummaryDto
{
    public int Month { get; set; }
    public int Year { get; set; }
    public string MonthName { get; set; } = string.Empty;
    public decimal TotalExpense { get; set; }
    public int ExpenseCount { get; set; }
}
