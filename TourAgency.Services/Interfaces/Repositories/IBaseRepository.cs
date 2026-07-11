using System.Linq.Expressions;

namespace TourAgency.Services.Interfaces.Repositories;

public interface IBaseRepository<T> where T : class
{
    Task<T?> GetByIdAsync(params object[] keyValues);
    Task<IQueryable<T>> QuaryAsync(Expression<Func<T, bool>> predicate);
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);

    T? GetById(params object[] keyValues);
    IQueryable<T> Quary(Expression<Func<T, bool>> predicate);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}