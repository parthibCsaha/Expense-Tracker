using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    [HttpGet("{year:int}/{month:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<ExpenseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<ExpenseDto>>> GetByMonth(
        int year,
        int month,
        CancellationToken cancellationToken)
    {
        var expenses = await _expenseService.GetExpensesByMonthAsync(year, month, cancellationToken);
        return Ok(expenses);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExpenseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExpenseDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var expense = await _expenseService.GetExpenseByIdAsync(id, cancellationToken);
        return Ok(expense);
    }

    [HttpPost("{year:int}/{month:int}")]
    [ProducesResponseType(typeof(ExpenseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExpenseDto>> Create(
        int year,
        int month,
        [FromBody] CreateExpenseDto dto,
        CancellationToken cancellationToken)
    {
        var created = await _expenseService.CreateExpenseAsync(year, month, dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ExpenseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExpenseDto>> Update(
        int id,
        [FromBody] UpdateExpenseDto dto,
        CancellationToken cancellationToken)
    {
        var updated = await _expenseService.UpdateExpenseAsync(id, dto, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _expenseService.DeleteExpenseAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpGet("summary/{year:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<MonthSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<MonthSummaryDto>>> GetMonthlySummary(
        int year,
        CancellationToken cancellationToken)
    {
        var summaries = await _expenseService.GetMonthSummariesAsync(year, cancellationToken);
        return Ok(summaries);
    }
}
