namespace ExpenseTracker.Domain.Models;

public sealed record MonthlyExpenseSummary(
    int Year,
    int Month,
    decimal TotalExpense,
    int ExpenseCount);
