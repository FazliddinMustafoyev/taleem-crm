using Microsoft.EntityFrameworkCore;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class GroupRepository : Repository<Group>, IGroupRepository
{
    public GroupRepository(TaleemDbContext _context)
        : base(_context)
    {
    }

    public override async Task<List<Group>> GetAllAsync()
    {
        return await _dbSet
            .Include(g => g.Course)
            .Include(g => g.Teacher)
            .Include(g => g.Students)
            .Include(g => g.Room)
            .ToListAsync();
    }

    public override async Task<Group?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(g => g.Course)
            .Include(g => g.Teacher)
            .Include(g => g.Students)
            .Include(g => g.Room)
            .FirstOrDefaultAsync(g => g.Id == id);
    }
}
