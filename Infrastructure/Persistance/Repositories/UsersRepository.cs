using Domain.Entities;

namespace Infrastructure.Persistance.Repositories
{
    public class UsersRepository : BaseRepository<Users>, IUsersRepository
    {
        public readonly ApplicationDbContext _dbcontext;
        public UsersRepository(ApplicationDbContext dbcontext) : base(dbcontext)
        {
            _dbcontext = dbcontext;
        }
    }
}
