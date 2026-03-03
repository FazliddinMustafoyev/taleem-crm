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

    public async Task<List<Payment>> GetUnpaidAsync()
    {
        return await _dbSet
            .Where(p => p.Status == PaymentStatus.UnPaid)
            .ToListAsync();
    }
}
