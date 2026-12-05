using ExpenseTracker.Domain.Entities;
using ExpenseTracker.Domain.Exceptions;

namespace ExpenseTracker.UnitTests;

public sealed class ExpenseEntityTests
{
    [Fact]
    public void Create_WithValidData_TrimsSubjectAndRoundsAmount()
    {
        var date = new DateTime(2026, 12, 5, 14, 30, 0);

        var expense = Expense.Create("  Groceries  ", 45.678m, date, 2026, 12);

        Assert.Equal("Groceries", expense.Subject);
        Assert.Equal(45.68m, expense.Amount);
        Assert.Equal(new DateTime(2026, 12, 5), expense.Date);
        Assert.Equal(2026, expense.Year);
        Assert.Equal(12, expense.Month);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankSubject_ThrowsDomainValidationException(string subject)
    {
        Assert.Throws<DomainValidationException>(() =>
            Expense.Create(subject, 10m, new DateTime(2026, 12, 1), 2026, 12));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5.5)]
    public void Create_WithNonPositiveAmount_ThrowsDomainValidationException(decimal amount)
    {
        Assert.Throws<DomainValidationException>(() =>
            Expense.Create("Coffee", amount, new DateTime(2026, 12, 1), 2026, 12));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Create_WithInvalidMonth_ThrowsDomainValidationException(int month)
    {
        Assert.Throws<DomainValidationException>(() =>
            Expense.Create("Coffee", 5m, new DateTime(2026, 12, 1), 2026, month));
    }

    [Fact]
    public void Update_UpdatesFieldsAndSyncsYearAndMonthWithDate()
    {
        var expense = Expense.Create("Internet", 60m, new DateTime(2026, 11, 10), 2026, 11);

        expense.Update("  Fiber Internet  ", 65.5m, new DateTime(2026, 12, 12));

        Assert.Equal("Fiber Internet", expense.Subject);
        Assert.Equal(65.5m, expense.Amount);
        Assert.Equal(new DateTime(2026, 12, 12), expense.Date);
        Assert.Equal(2026, expense.Year);
        Assert.Equal(12, expense.Month);
        Assert.NotNull(expense.UpdatedAt);
    }
}
