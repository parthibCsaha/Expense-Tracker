using ExpenseTracker.Domain.Exceptions;

namespace ExpenseTracker.Domain.Entities;

public class Expense
{
    public int Id { get; private set; }
    public string Subject { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Expense() { }

    public static Expense Create(string subject, decimal amount, DateTime date, int year, int month)
    {
        Validate(subject, amount, year, month);

        return new Expense
        {
            Subject = subject.Trim(),
            Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero),
            Date = date.Date,
            Year = year,
            Month = month,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Update(string subject, decimal amount, DateTime date)
    {
        Validate(subject, amount, date.Year, date.Month);

        Subject = subject.Trim();
        Amount = decimal.Round(amount, 2, MidpointRounding.AwayFromZero);
        Date = date.Date;
        Year = date.Year;
        Month = date.Month;
        UpdatedAt = DateTime.UtcNow;
    }

    private static void Validate(string subject, decimal amount, int year, int month)
    {
        if (string.IsNullOrWhiteSpace(subject))
            throw new DomainValidationException("Subject is required.");

        if (subject.Trim().Length > 200)
            throw new DomainValidationException("Subject cannot exceed 200 characters.");

        if (amount <= 0)
            throw new DomainValidationException("Expense amount must be greater than zero.");

        if (month < 1 || month > 12)
            throw new DomainValidationException("Month must be between 1 and 12.");

        if (year < 1900 || year > 2100)
            throw new DomainValidationException("Year must be between 1900 and 2100.");
    }
}
