using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistance
{
    public class BaseRepository<TEntity> : IBaseRepository<TEntity> where TEntity : class
    {
        private readonly ApplicationDbContext _context;
        public IUnitOfWork UnitOfWork
        {
            get
            {
                return _context;
            }
        }
        public BaseRepository(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Task DeleteAsync(long id, CancellationToken cancelationToken)
        {
            return null;
            //throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(long id, CancellationToken cancelationToken)
        {
            return null;
            //throw new NotImplementedException();
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancelationToken)
        {
            return await _context.Set<TEntity>().ToListAsync(cancelationToken);
        }

        public Task<TEntity?> GetByIdAsync(long id, CancellationToken cancelationToken)
        {
            return null;
            //throw new NotImplementedException();
        }

        public Task UpdateAsync(TEntity entity, CancellationToken cancelationToken)
        {
            return null;
            //throw new NotImplementedException();
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity, CancellationToken cancelationToken)
        {
            _context.Set<TEntity>().Add(entity);
            await _context.SaveChangesAsync(cancelationToken);
            return entity;
        }

        public virtual TEntity Add(TEntity entity)
        {
            return _context.Set<TEntity>().Add(entity).Entity;
        }

        public virtual async Task SaveChangesAsync(CancellationToken cancellationToken) { 
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IEnumerable<T>> QueryProcedure<T>(string procedureName, CancellationToken cancellationToken = default, params SqlParameter[] sqlParameters) where T : class
        {
            var query = $"EXEC {procedureName} {string.Join(", ", sqlParameters.Select(s => $"@{s.ParameterName}"))}";

            return await _context.Database
                .SqlQueryRaw<T>(query, sqlParameters as object[])
                .ToListAsync(cancellationToken);
        }

    }
}
