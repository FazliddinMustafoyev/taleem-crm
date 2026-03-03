using Microsoft.EntityFrameworkCore;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class AttendanceRepository : Repository<Attendance>, IAttendanceRepository
{
    public AttendanceRepository(TaleemDbContext context)
        : base(context)
    {
    }

    public async Task<List<Attendance>> GetByGroupIdAsync(int groupId)
    {
        return await _dbSet
            .Include(a => a.Student)
            .Include(a => a.Group)
            .Where(a => a.Group.Id == groupId)
            .ToListAsync();
    }

    public async Task<List<Attendance>> GetByStudentIdAsync(int studentId)
    {
        return await _dbSet
            .Include(a => a.Student)
            .Include(a => a.Group)
            .Where(a => a.Student.Id == studentId)
            .ToListAsync();
    }
}
