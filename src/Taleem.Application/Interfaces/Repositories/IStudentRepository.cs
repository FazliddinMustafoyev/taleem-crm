using Taleem.Domain.Entities;

namespace Taleem.Application.Repositories;


public interface IStudentRepository : IRepository<Student>
{
    Task<List<Student>> GetByGroupIdAsync(int groupId);
    Task<List<Student>> GetDebtorsAsync();
}
