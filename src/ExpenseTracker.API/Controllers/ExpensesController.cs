using ExpenseTracker.Application.DTOs;
using ExpenseTracker.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTracker.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseService _expenseService;

    public ExpensesController(IExpenseService expenseService)
    {
        _expenseService = expenseService;
    }

    // GET api/expenses/2026/11
    [HttpGet("{year:int}/{month:int}")]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetByMonth(int year, int month)
    {
        if (month < 1 || month > 12) return BadRequest("Month must be between 1 and 12.");
        var expenses = await _expenseService.GetExpensesByMonthAsync(year, month);
        return Ok(expenses);
    }

    // GET api/expenses/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExpenseDto>> GetById(int id)
    {
        var expense = await _expenseService.GetExpenseByIdAsync(id);
        if (expense is null) return NotFound();
        return Ok(expense);
    }

    // POST api/expenses/2026/11
    [HttpPost("{year:int}/{month:int}")]
    public async Task<ActionResult<ExpenseDto>> Create(int year, int month, [FromBody] CreateExpenseDto dto)
    {
        if (month < 1 || month > 12) return BadRequest("Month must be between 1 and 12.");
        var created = await _expenseService.CreateExpenseAsync(year, month, dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    // PUT api/expenses/5
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ExpenseDto>> Update(int id, [FromBody] UpdateExpenseDto dto)
    {
        var updated = await _expenseService.UpdateExpenseAsync(id, dto);
        if (updated is null) return NotFound();
        return Ok(updated);
    }

    // DELETE api/expenses/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _expenseService.DeleteExpenseAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }

    // GET api/expenses/summary/2026
    [HttpGet("summary/{year:int}")]
    public async Task<ActionResult<IEnumerable<MonthSummaryDto>>> GetMonthlySummary(int year)
    {
        var summaries = await _expenseService.GetMonthSummariesAsync(year);
        return Ok(summaries);
    }
}
