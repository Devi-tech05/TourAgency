using Microsoft.EntityFrameworkCore;
using TourAgency.Repositories.Database;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

public abstract class BaseRepository<T> : IBaseRepository<T> where T : class
{
    protected readonly TourAgencyDbContext _context;
    protected readonly DbSet<T> _dbSet;

    protected BaseRepository(TourAgencyDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _dbSet = context.Set<T>();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
        => throw new NotImplementedException();

    public virtual async Task<IEnumerable<T>> GetAllAsync()
        => throw new NotImplementedException();

    public virtual async Task AddAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public virtual async Task UpdateAsync(T entity)
    {
        throw new NotImplementedException();
    }

    public virtual async Task DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }
}
