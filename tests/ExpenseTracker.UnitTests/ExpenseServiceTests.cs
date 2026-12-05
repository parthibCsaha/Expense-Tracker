using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Services;
using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Exceptions;
using ExpenseTracker.Domain.Interfaces;
using ExpenseTracker.Domain.Models;

namespace ExpenseTracker.UnitTests;

public sealed class ExpenseServiceTests
{
    private sealed class InMemoryExpenseRepository : IExpenseRepository
    {
        private readonly List<Expense> _items = new();
        private int _nextId = 1;

        public Task<IReadOnlyList<Expense>> GetByMonthAsync(
            int year,
            int month,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<Expense> result = _items
                .Where(e => e.Year == year && e.Month == month)
                .OrderByDescending(e => e.Date)
                .ToList();
            return Task.FromResult(result);
        }

        public Task<Expense?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(_items.FirstOrDefault(e => e.Id == id));
        }

        public Task<Expense> AddAsync(Expense expense, CancellationToken cancellationToken = default)
        {
            typeof(Expense).GetProperty(nameof(Expense.Id))!.SetValue(expense, _nextId++);
            _items.Add(expense);
            return Task.FromResult(expense);
        }

        public Task UpdateAsync(Expense expense, CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task DeleteAsync(Expense expense, CancellationToken cancellationToken = default)
        {
            _items.Remove(expense);
            return Task.CompletedTask;
        }

        public Task<IReadOnlyList<MonthlyExpenseSummary>> GetYearlySummaryAsync(
            int year,
            CancellationToken cancellationToken = default)
        {
            IReadOnlyList<MonthlyExpenseSummary> summaries = _items
                .Where(e => e.Year == year)
                .GroupBy(e => e.Month)
                .Select(g => new MonthlyExpenseSummary(year, g.Key, g.Sum(x => x.Amount), g.Count()))
                .ToList();
            return Task.FromResult(summaries);
        }
    }

    [Fact]
    public async Task CreateAndGetByMonth_StoresUnderSelectedMonth()
    {
        var repo = new InMemoryExpenseRepository();
        var service = new ExpenseService(repo);

        var created = await service.CreateExpenseAsync(2026, 12, new CreateExpenseDto
        {
            Subject = "Rent",
            Amount = 1200m,
            Date = new DateTime(2026, 12, 1)
        });

        var list = await service.GetExpensesByMonthAsync(2026, 12);

        Assert.Single(list);
        Assert.Equal(created.Id, list[0].Id);
        Assert.Equal("Rent", list[0].Subject);
        Assert.Equal(1200m, list[0].Amount);
        Assert.Equal(12, list[0].Month);
        Assert.Equal(2026, list[0].Year);
    }

    [Fact]
    public async Task GetMonthSummariesAsync_ReturnsAll12MonthsWithTotals()
    {
        var repo = new InMemoryExpenseRepository();
        var service = new ExpenseService(repo);

        await service.CreateExpenseAsync(2026, 1, new CreateExpenseDto
        {
            Subject = "Utilities",
            Amount = 100m,
            Date = new DateTime(2026, 1, 15)
        });
        await service.CreateExpenseAsync(2026, 12, new CreateExpenseDto
        {
            Subject = "Groceries",
            Amount = 75.50m,
            Date = new DateTime(2026, 12, 1)
        });
        await service.CreateExpenseAsync(2026, 12, new CreateExpenseDto
        {
            Subject = "Internet",
            Amount = 50m,
            Date = new DateTime(2026, 12, 2)
        });

        var summaries = await service.GetMonthSummariesAsync(2026);

        Assert.Equal(12, summaries.Count);
        Assert.Equal(100m, summaries[0].TotalExpense);
        Assert.Equal(1, summaries[0].ExpenseCount);
        Assert.Equal(0m, summaries[5].TotalExpense);
        Assert.Equal(125.50m, summaries[11].TotalExpense);
        Assert.Equal(2, summaries[11].ExpenseCount);
    }

    [Fact]
    public async Task DeleteExpenseAsync_WhenMissing_ThrowsNotFoundException()
    {
        var repo = new InMemoryExpenseRepository();
        var service = new ExpenseService(repo);

        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteExpenseAsync(999));
    }
}
