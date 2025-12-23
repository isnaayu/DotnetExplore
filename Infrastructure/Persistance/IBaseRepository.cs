using Microsoft.Data.SqlClient;

namespace Infrastructure.Persistance
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(long id, CancellationToken cancelationToken);
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken cancelationToken);
        Task<TEntity> AddAsync(TEntity entity, CancellationToken cancelationToken);
        TEntity Add(TEntity entity);
        Task UpdateAsync(TEntity entity, CancellationToken cancelationToken);
        Task DeleteAsync(long id, CancellationToken cancelationToken);
        Task<bool> ExistsAsync(long id, CancellationToken cancelationToken);
        Task SaveChangesAsync(CancellationToken cancelationToken);
        Task<IEnumerable<T>> QueryProcedure<T>(string procedureName, CancellationToken cancellationToken = default, params SqlParameter[] sqlParameters)
            where T : class;
    }
}
