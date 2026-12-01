using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Exceptions;
using ExpenseTracker.Domain.Interfaces;
using System.Globalization;

namespace ExpenseTracker.Application.Services;

public sealed class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _repository;

    public ExpenseService(IExpenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<ExpenseDto>> GetExpensesByMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        ValidateYearAndMonth(year, month);
        var expenses = await _repository.GetByMonthAsync(year, month, cancellationToken);
        return expenses.Select(MapToDto).ToList();
    }

    public async Task<ExpenseDto> GetExpenseByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var expense = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Expense), id);

        return MapToDto(expense);
    }

    public async Task<ExpenseDto> CreateExpenseAsync(
        int year,
        int month,
        CreateExpenseDto dto,
        CancellationToken cancellationToken = default)
    {
        var expense = Expense.Create(dto.Subject, dto.Amount, dto.Date, year, month);
        var created = await _repository.AddAsync(expense, cancellationToken);
        return MapToDto(created);
    }

    public async Task<ExpenseDto> UpdateExpenseAsync(
        int id,
        UpdateExpenseDto dto,
        CancellationToken cancellationToken = default)
    {
        var expense = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Expense), id);

        expense.Update(dto.Subject, dto.Amount, dto.Date);
        await _repository.UpdateAsync(expense, cancellationToken);
        return MapToDto(expense);
    }

    public async Task DeleteExpenseAsync(int id, CancellationToken cancellationToken = default)
    {
        var expense = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Expense), id);

        await _repository.DeleteAsync(expense, cancellationToken);
    }

    public async Task<IReadOnlyList<MonthSummaryDto>> GetMonthSummariesAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        if (year < 1900 || year > 2100)
            throw new DomainValidationException("Year must be between 1900 and 2100.");

        var aggregated = await _repository.GetYearlySummaryAsync(year, cancellationToken);
        var byMonth = aggregated.ToDictionary(s => s.Month);

        var summaries = new List<MonthSummaryDto>(12);
        for (int m = 1; m <= 12; m++)
        {
            byMonth.TryGetValue(m, out var entry);
            summaries.Add(new MonthSummaryDto
            {
                Month = m,
                Year = year,
                MonthName = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(m),
                TotalExpense = entry?.TotalExpense ?? 0m,
                ExpenseCount = entry?.ExpenseCount ?? 0
            });
        }

        return summaries;
    }

    private static void ValidateYearAndMonth(int year, int month)
    {
        if (year < 1900 || year > 2100)
            throw new DomainValidationException("Year must be between 1900 and 2100.");

        if (month < 1 || month > 12)
            throw new DomainValidationException("Month must be between 1 and 12.");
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
