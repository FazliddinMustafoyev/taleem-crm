using Microsoft.EntityFrameworkCore;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Domain.Entities;
using Taleem.Domain.Entities.Common;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class PaymentRepository : Repository<Payment>, IPaymentRepository
{
    public PaymentRepository(TaleemDbContext context)
        : base(context)
    {
    }

    public override async Task<List<Payment>> GetAllAsync()
    {
        return await _dbSet
            .Include(p => p.Student)
                .ThenInclude(s => s.Group)
            .ToListAsync();
    }

    public override async Task<Payment?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Student)
                .ThenInclude(s => s.Group)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Payment>> GetUnpaidAsync()
    {
        return await _dbSet
            .Include(p => p.Student)
                .ThenInclude(s => s.Group)
            .Where(p => p.Status == PaymentStatus.UnPaid)
            .ToListAsync();
    }
}
