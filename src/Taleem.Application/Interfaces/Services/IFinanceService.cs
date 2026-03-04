using System.Collections.Generic;
using System.Threading.Tasks;
using Taleem.Application.DTOs.Finance;

namespace Taleem.Application.Interfaces.Services;

public interface IFinanceService
{
    Task<DashboardStatsDto> GetDashboardStatsAsync(int month, int year);
    
    // Expense management
    Task<IEnumerable<ExpenseDto>> GetExpensesAsync();
    Task<ExpenseDto> CreateExpenseAsync(CreateExpenseDto dto);
    Task DeleteExpenseAsync(int id);
    
    // Teacher advance management
    Task<IEnumerable<TeacherAdvanceDto>> GetTeacherAdvancesAsync();
    Task<TeacherAdvanceDto> CreateTeacherAdvanceAsync(CreateTeacherAdvanceDto dto);
    Task DeleteTeacherAdvanceAsync(int id);
}
