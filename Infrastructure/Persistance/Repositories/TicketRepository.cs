using Domain.Entities;

namespace Infrastructure.Persistance.Repositories
{
    public class TicketRepository : BaseRepository<Ticket>, ITicketRepository
    {
        public readonly ApplicationDbContext _dbContext;
        public TicketRepository(ApplicationDbContext context) : base(context)
        {
            _dbContext = context;
        }
    }
}
