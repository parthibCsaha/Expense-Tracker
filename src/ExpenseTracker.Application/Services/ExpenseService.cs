using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Interfaces;
using System.Globalization;

namespace ExpenseTracker.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repository;

    public ExpenseService(IExpenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ExpenseDto>> GetExpensesByMonthAsync(int year, int month)
    {
        var expenses = await _repository.GetByMonthAsync(year, month);
        return expenses.Select(MapToDto);
    }

    public async Task<ExpenseDto?> GetExpenseByIdAsync(int id)
    {
        var expense = await _repository.GetByIdAsync(id);
        return expense is null ? null : MapToDto(expense);
    }

    public async Task<ExpenseDto> CreateExpenseAsync(int year, int month, CreateExpenseDto dto)
    {
        var expense = new Expense
        {
            Subject = dto.Subject,
            Amount = dto.Amount,
            Date = dto.Date,
            Month = month,
            Year = year,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.AddAsync(expense);
        return MapToDto(created);
    }

    public async Task<ExpenseDto?> UpdateExpenseAsync(int id, UpdateExpenseDto dto)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense is null) return null;

        expense.Subject = dto.Subject;
        expense.Amount = dto.Amount;
        expense.Date = dto.Date;

        await _repository.UpdateAsync(expense);
        return MapToDto(expense);
    }

    public async Task<bool> DeleteExpenseAsync(int id)
    {
        var expense = await _repository.GetByIdAsync(id);
        if (expense is null) return false;

        await _repository.DeleteAsync(id);
        return true;
    }

    public async Task<IEnumerable<MonthSummaryDto>> GetMonthSummariesAsync(int year)
    {
        // Return all 12 months with summary data
        var summaries = new List<MonthSummaryDto>();
        for (int m = 1; m <= 12; m++)
        {
            var expenses = await _repository.GetByMonthAsync(year, m);
            var list = expenses.ToList();
            summaries.Add(new MonthSummaryDto
            {
                Month = m,
                Year = year,
                MonthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(m),
                TotalExpense = list.Sum(e => e.Amount),
                ExpenseCount = list.Count
            });
        }
        return summaries;
    }

    private static ExpenseDto MapToDto(Expense expense) => new()
    {
        Id = expense.Id,
        Subject = expense.Subject,
        Amount = expense.Amount,
        Date = expense.Date,
        Month = expense.Month,
        Year = expense.Year
    };
}
