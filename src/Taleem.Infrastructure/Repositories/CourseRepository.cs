using Microsoft.EntityFrameworkCore;
using Taleem.Application.Interfaces.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class CourseRepository : Repository<Course>, ICourseRepository
{
    public CourseRepository(TaleemDbContext context)
        : base(context)
    {
    }

    public override async Task<List<Course>> GetAllAsync()
    {
        return await _dbSet
            .Include(c => c.Teachers)
            .Include(c => c.Groups)
            .ToListAsync();
    }

    public override async Task<Course?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(c => c.Teachers)
            .Include(c => c.Groups)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}
