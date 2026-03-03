using Taleem.Application.Repositories;
using Taleem.Domain.Entities;

namespace Taleem.Application.Interfaces.Repositories;

public interface IAttendanceRepository : IRepository<Attendance>
{
    Task<List<Attendance>> GetByGroupIdAsync(int groupId);
    Task<List<Attendance>> GetByStudentIdAsync(int studentId);
}
