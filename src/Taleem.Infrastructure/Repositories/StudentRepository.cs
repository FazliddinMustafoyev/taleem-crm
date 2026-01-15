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
    public async Task<List<Student>> GetByGroupIdAsync(int groupId)
    {
        return await _dbSet.Where(s => s.GroupId == groupId).ToListAsync();
    }

    public async Task<List<Student>> GetDebtorsAsync()
    {
        return await _dbSet
            .Include(s => s.Payment)
            .Where(s => s.Payment != null &&
                        s.Payment.Status == PaymentStatus.UnPaid)
            .ToListAsync();
    }

}
