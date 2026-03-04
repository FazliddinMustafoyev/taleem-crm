using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Taleem.Application.DTOs.Finance;
using Taleem.Application.Interfaces.Services;

namespace Taleem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FinanceController : ControllerBase
{
    private readonly IFinanceService _financeService;

    public FinanceController(IFinanceService financeService)
    {
        _financeService = financeService;
    }

    [HttpGet("stats")]
    public async Task<ActionResult<DashboardStatsDto>> GetStats([FromQuery] int month, [FromQuery] int year)
    {
        if (month == 0 || year == 0)
        {
            var now = DateTime.UtcNow;
            month = now.Month;
            year = now.Year;
        }
        var stats = await _financeService.GetDashboardStatsAsync(month, year);
        return Ok(stats);
    }

    [HttpGet("expenses")]
    public async Task<ActionResult<IEnumerable<ExpenseDto>>> GetExpenses()
    {
        var expenses = await _financeService.GetExpensesAsync();
        return Ok(expenses);
    }

    [HttpPost("expenses")]
    public async Task<ActionResult<ExpenseDto>> CreateExpense(CreateExpenseDto dto)
    {
        var expense = await _financeService.CreateExpenseAsync(dto);
        return Ok(expense);
    }

    [HttpDelete("expenses/{id}")]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        await _financeService.DeleteExpenseAsync(id);
        return NoContent();
    }

    [HttpGet("advances")]
    public async Task<ActionResult<IEnumerable<TeacherAdvanceDto>>> GetAdvances()
    {
        var advances = await _financeService.GetTeacherAdvancesAsync();
        return Ok(advances);
    }

    [HttpPost("advances")]
    public async Task<ActionResult<TeacherAdvanceDto>> CreateAdvance(CreateTeacherAdvanceDto dto)
    {
        var advance = await _financeService.CreateTeacherAdvanceAsync(dto);
        return Ok(advance);
    }

    [HttpDelete("advances/{id}")]
    public async Task<IActionResult> DeleteAdvance(int id)
    {
        await _financeService.DeleteTeacherAdvanceAsync(id);
        return NoContent();
    }
}
