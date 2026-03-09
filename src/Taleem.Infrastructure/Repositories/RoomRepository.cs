using Microsoft.EntityFrameworkCore;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class RoomRepository : Repository<Room>, IRoomRepository
{
    public RoomRepository(TaleemDbContext context) : base(context)
    {
    }

    public override async Task<List<Room>> GetAllAsync()
    {
        return await _dbSet.Include(r => r.Groups).ToListAsync();
    }

    public override async Task<Room?> GetByIdAsync(int id)
    {
        return await _dbSet.Include(r => r.Groups).FirstOrDefaultAsync(r => r.Id == id);
    }
}
