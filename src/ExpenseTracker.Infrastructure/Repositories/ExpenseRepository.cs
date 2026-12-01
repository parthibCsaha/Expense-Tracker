using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Interfaces;
using ExpenseTracker.Domain.Models;
using ExpenseTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTracker.Infrastructure.Repositories;

public sealed class ExpenseRepository : IExpenseRepository
{
    private readonly AppDbContext _context;

    public ExpenseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Expense>> GetByMonthAsync(
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .AsNoTracking()
            .Where(e => e.Year == year && e.Month == month)
            .OrderByDescending(e => e.Date)
            .ThenByDescending(e => e.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<Expense?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.Expenses
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Expense> AddAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        await _context.Expenses.AddAsync(expense, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return expense;
    }

    public async Task UpdateAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        _context.Expenses.Update(expense);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(Expense expense, CancellationToken cancellationToken = default)
    {
        _context.Expenses.Remove(expense);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MonthlyExpenseSummary>> GetYearlySummaryAsync(
        int year,
        CancellationToken cancellationToken = default)
    {
        // SQLite does not support Sum on decimal directly in SQL; project Amount to double or group after selecting minimal fields
        var rows = await _context.Expenses
            .AsNoTracking()
            .Where(e => e.Year == year)
            .Select(e => new { e.Month, e.Amount })
            .ToListAsync(cancellationToken);

        return rows
            .GroupBy(e => e.Month)
            .Select(g => new MonthlyExpenseSummary(
                year,
                g.Key,
                g.Sum(x => x.Amount),
                g.Count()))
            .OrderBy(s => s.Month)
            .ToList();
    }
}
