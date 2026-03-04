using Microsoft.EntityFrameworkCore;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class TeacherRepository : Repository<Teacher>, ITeacherRepository
{
    public TeacherRepository(TaleemDbContext context)
        : base(context)
    {

    }

    public override async Task<List<Teacher>> GetAllAsync()
    {
        return await _dbSet
            .Include(t => t.Course)
            .Include(t => t.Groups)
            .ToListAsync();
    }

    public override async Task<Teacher?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Course)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Students)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
    public async Task<List<Teacher>> FilterTeachersByCourseId(int courseId)
    {
        return await _dbSet.Where(t => t.CourseId == courseId).ToListAsync();
    }

    public async Task<Teacher?> GetTeacherWithDetailsAsync(int id)
    {
        return await _dbSet
            .Include(t => t.Course)
            .Include(t => t.Groups)
                .ThenInclude(g => g.Students)
                    .ThenInclude(s => s.Payments)
            .FirstOrDefaultAsync(t => t.Id == id);
    }
}
