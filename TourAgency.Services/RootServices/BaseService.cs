using System.Linq.Expressions;
using TourAgency.Services.Interfaces.Repositories;
using TourAgency.Services.Interfaces.Services;

namespace TourAgency.Services.RootServices;

public abstract class BaseService<T> : IBaseService<T> where T : class
{
    private readonly IBaseRepository<T> _repository;

    protected BaseService(IBaseRepository<T> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository), "Repository cannot be null.");
    }

    //TODO: ვიცი, რომ ჩვეულებრივებიც უნდა, მაგრამ ჯერ იყოს ასე :)

    public Task<T?> GetByIdAsync(params object[] keyValues)
        => _repository.GetByIdAsync(keyValues);

    public Task<IQueryable<T>> GetAllAsync(Expression<Func<T, bool>> predicate)
        => _repository.QuaryAsync(predicate);

    public Task CreateAsync(T entity)
        => _repository.AddAsync(entity);

    public Task UpdateAsync(T entity)
        => _repository.UpdateAsync(entity);

    public Task DeleteAsync(T entity)
        => _repository.DeleteAsync(entity);
}
