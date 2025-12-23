using Domain.Entities;

namespace Infrastructure.Persistance.Repositories
{
    public class OrdersRepository : BaseRepository<Orders>, IOrdersRepository
    {
        public readonly ApplicationDbContext _dbContext;
        public OrdersRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
    }
}
