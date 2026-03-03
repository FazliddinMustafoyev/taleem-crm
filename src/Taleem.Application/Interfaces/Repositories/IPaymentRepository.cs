using Taleem.Application.Repositories;
using Taleem.Domain.Entities;

namespace Taleem.Application.Interfaces.Repositories;

public interface IPaymentRepository : IRepository<Payment>
{
    Task<List<Payment>> GetUnpaidAsync();
}
