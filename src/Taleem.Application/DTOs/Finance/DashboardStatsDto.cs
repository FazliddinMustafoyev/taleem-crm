using System.Collections.Generic;

namespace Taleem.Application.DTOs.Finance;

public class DashboardStatsDto
{
    public decimal TotalStudentIncome { get; set; }
    public decimal TotalTeacherSalaries { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit => TotalStudentIncome - TotalTeacherSalaries - TotalExpenses;
    
    public List<TeacherStatsDto> TeacherStats { get; set; } = new();
    public List<MonthlyComparisonDto> StudentGrowth { get; set; } = new();
}

public class TeacherStatsDto
{
    public int TeacherId { get; set; }
    public string TeacherName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public decimal TotalMonthlySalary { get; set; }
    public decimal TotalAdvances { get; set; }
    public decimal RemainingSalary => TotalMonthlySalary - TotalAdvances;
}

public class MonthlyComparisonDto
{
    public string MonthName { get; set; } = string.Empty;
    public int StudentCount { get; set; }
    public int Difference { get; set; }
}
