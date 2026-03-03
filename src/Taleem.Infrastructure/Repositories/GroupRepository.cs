using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class GroupRepository : Repository<Group>, IGroupRepository
{
    public GroupRepository(TaleemDbContext _context)
        :base(_context)
    {

    }
}
