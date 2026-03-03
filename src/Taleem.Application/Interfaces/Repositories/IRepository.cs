using Taleem.Domain.Entities.Common;

namespace Taleem.Application.Repositories;

public interface IRepository<T> where T: BaseEntity
{
    Task<T?> GetByIdAsync(int id);
    Task<List<T>> GetAllAsync();
    Task AddAsync(T entity);
    void Delete(T entity);
    void Update(T entity);
    Task SaveChangesAsync();
}
