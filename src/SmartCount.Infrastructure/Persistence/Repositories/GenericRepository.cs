using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Common.Interfaces;

namespace SmartCount.Infrastructure.Persistence.Repositories;

public class GenericRepository<TEntity> : IRepository<TEntity>where TEntity : class
{
    protected readonly SmartCountContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    public GenericRepository(SmartCountContext context)
    {
        _context = context;
        _dbSet = context.Set<TEntity>();
    }

    public async Task<TEntity?> GetByIdAsync(int id,CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IReadOnlyCollection<TEntity>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }
}