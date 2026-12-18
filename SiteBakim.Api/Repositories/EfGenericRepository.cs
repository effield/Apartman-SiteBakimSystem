using Microsoft.EntityFrameworkCore;
using SiteBakim.Api.Data;
using SiteBakim.Api.Entities;

namespace SiteBakim.Api.Repositories;

public class EfGenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly SiteBakimDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public EfGenericRepository(SiteBakimDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<T> AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(T entity)
    {
        _context.Entry(entity).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity != null)
        {
            _dbSet.Remove(entity);
            await _context.SaveChangesAsync();
        }
    }
}
