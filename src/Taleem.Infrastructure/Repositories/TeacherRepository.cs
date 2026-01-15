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
    public async Task<List<Teacher>> FilterTeachersByCourseId(int courseId)
    {
        return await _dbSet.Where(t => t.CourseId == courseId).ToListAsync();
    }
}
