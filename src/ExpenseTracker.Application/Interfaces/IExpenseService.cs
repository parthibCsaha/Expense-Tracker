using ExpenseTracker.Application.DTOs;

namespace ExpenseTracker.Application.Interfaces;

public interface IExpenseService
{
    Task<IReadOnlyList<ExpenseDto>> GetExpensesByMonthAsync(int year, int month, CancellationToken cancellationToken = default);
    Task<ExpenseDto> GetExpenseByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ExpenseDto> CreateExpenseAsync(int year, int month, CreateExpenseDto dto, CancellationToken cancellationToken = default);
    Task<ExpenseDto> UpdateExpenseAsync(int id, UpdateExpenseDto dto, CancellationToken cancellationToken = default);
    Task DeleteExpenseAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<MonthSummaryDto>> GetMonthSummariesAsync(int year, CancellationToken cancellationToken = default);
}
