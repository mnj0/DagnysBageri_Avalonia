using Core.Entities;
using Core.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GenericRepository<T>(DagnysDbContext context) : IGenericRepository<T> where T : BaseEntity
{
    public void Add(T entity) => context.Set<T>().Add(entity);

    public void Delete(T entity) => context.Set<T>().Remove(entity);

    public async Task<T?> FindByIdAsync(int id) => await context.Set<T>().FindAsync(id);

    public async Task<IReadOnlyList<T>> ListAllAsync() => await context.Set<T>().ToListAsync();

    public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> specification)
        => await QueryGenerator<T>.CreateQuery(context.Set<T>().AsQueryable(), specification).ToListAsync();

    public async Task<bool> SaveAllAsync() => await context.SaveChangesAsync() > 0;

    public void Update(T entity) => context.Set<T>().Update(entity);
}
