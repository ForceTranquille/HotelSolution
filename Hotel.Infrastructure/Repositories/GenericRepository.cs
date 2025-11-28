using Microsoft.EntityFrameworkCore;
using Hotel.Application.Interfaces;
using Hotel.Infrastructure.Data;

namespace Hotel.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly HotelDbContext _ctx;

    public GenericRepository(HotelDbContext ctx)
    {
        _ctx = ctx;
    }

    public virtual async Task<T?> GetByIdAsync(object id) =>
        await _ctx.Set<T>().FindAsync(id);

    public virtual async Task<IEnumerable<T>> ListAsync() =>
        await _ctx.Set<T>().ToListAsync();

    public virtual async Task AddAsync(T entity) =>
        await _ctx.Set<T>().AddAsync(entity);

    public virtual void Update(T entity) =>
        _ctx.Set<T>().Update(entity);

    public virtual void Delete(T entity) =>
        _ctx.Set<T>().Remove(entity);

    public virtual async Task SaveChangesAsync() =>
        await _ctx.SaveChangesAsync();
}
