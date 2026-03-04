
using Microsoft.EntityFrameworkCore;
using Taleem.Application.Repositories;
using Taleem.Domain.Entities.Common;
using Taleem.Infrastructure.Persistence;

namespace Taleem.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : BaseEntity
{
    protected readonly TaleemDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(TaleemDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();  
    }
    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Delete(T entity)
    {
         _dbSet.Remove(entity);
    }

    public virtual async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual void Update(T entity)
    {
        _dbSet.Update(entity);
    }
    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
