using Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace Infrastructure.Persistance
{
    public interface IApplicationDbContext : IUnitOfWork
    {
        public DbSet<Users> Users { get; }
        public DbSet<Orders> Orders { get; }
        public DbSet<Ticket> Ticket { get; }
        
    }
}
