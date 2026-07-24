using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TourAgency.Services.Interfaces.Repositories;

namespace TourAgency.Repositories.Repositories;

internal abstract class BaseRepository<T> : IBaseRepository<T> where T : class
{
    private readonly DbContext _context;
    private readonly DbSet<T> _dbSet;

    protected BaseRepository(DbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task AddAsync(T entity) 
        => await _dbSet.AddAsync(entity);

    public async Task UpdateAsync(T entity) 
        => _dbSet.Update(entity);

    public async Task DeleteAsync(T entity) 
        => _dbSet.Remove(entity);

    public async Task<IQueryable<T>> QuaryAsync(Expression<Func<T, bool>> predicate)
        => await Task.FromResult(_dbSet.Where(predicate));

    public async Task<T?> GetByIdAsync(params object[] keyValues)
        => await _dbSet.FindAsync(keyValues);

    public void Add(T entity)
        => _dbSet.Add(entity);

    public void Update(T entity)
        => _dbSet.Update(entity);

    public void Delete(T entity)
        => _dbSet.Remove(entity);

    public IQueryable<T> Quary(Expression<Func<T, bool>> predicate)
        => _dbSet.Where(predicate);

    public T? GetById(params object[] keyValues)
        => _dbSet.Find(keyValues);
}