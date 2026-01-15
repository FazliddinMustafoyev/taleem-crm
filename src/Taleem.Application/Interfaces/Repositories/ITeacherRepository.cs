using Taleem.Domain.Entities;

namespace Taleem.Application.Repositories;

public interface ITeacherRepository : IRepository<Teacher>
{
    Task<List<Teacher>> FilterTeachersByCourseId(int courseId);
}
