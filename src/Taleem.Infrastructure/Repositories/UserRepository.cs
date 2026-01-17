using Taleem.Application.Interfaces.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class UserRepository : Repository<User>, IUserRepository
{
    public UserRepository(TaleemDbContext _context):
        base(_context)
    {

    }
}
