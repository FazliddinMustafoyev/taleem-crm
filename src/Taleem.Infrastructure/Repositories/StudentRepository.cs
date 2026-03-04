using Microsoft.EntityFrameworkCore;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;
using Taleem.Domain.Entities.Common;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class StudentRepository : Repository<Student>, IStudentRepository
{
    public StudentRepository(TaleemDbContext context)
        : base(context)
    {
    }

    public override async Task<List<Student>> GetAllAsync()
    {
        return await _dbSet
            .Include(s => s.Group)
            .Include(s => s.Payments)
            .ToListAsync();
    }

    public override async Task<Student?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(s => s.Group)
            .Include(s => s.Payments)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
    public async Task<List<Student>> GetByGroupIdAsync(int groupId)
    {
        return await _dbSet.Where(s => s.GroupId == groupId).ToListAsync();
    }

    public async Task<List<Student>> GetDebtorsAsync()
    {
        return await _dbSet
            .Include(s => s.Payments)
            .Where(s => s.Payments.Any(p => p.Status == PaymentStatus.UnPaid))
            .ToListAsync();
    }

}
