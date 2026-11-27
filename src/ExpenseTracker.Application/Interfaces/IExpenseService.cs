using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Interfaces;

public interface IExpenseService
{
    Task<IEnumerable<ExpenseDto>> GetExpensesByMonthAsync(int year, int month);
    Task<ExpenseDto?> GetExpenseByIdAsync(int id);
    Task<ExpenseDto> CreateExpenseAsync(int year, int month, CreateExpenseDto dto);
    Task<ExpenseDto?> UpdateExpenseAsync(int id, UpdateExpenseDto dto);
    Task<bool> DeleteExpenseAsync(int id);
    Task<IEnumerable<MonthSummaryDto>> GetMonthSummariesAsync(int year);
}
