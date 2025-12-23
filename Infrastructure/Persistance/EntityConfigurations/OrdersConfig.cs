using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations
{
    public class OrdersConfig : IEntityTypeConfiguration<Orders>
    {
        public void Configure(EntityTypeBuilder<Orders> builder)
        {
            builder.ToTable("ORDERS");
            builder.HasKey(e => e.OrdersId);
            builder.Property(e => e.OrdersId)
                   .HasColumnName("ID");
            builder.HasOne(e => e.Ticket)
                   .WithMany()
                   .HasForeignKey("TICKETID")
                   .HasPrincipalKey(t=> t.TicketId);
            builder.HasOne(e => e.User)
                     .WithMany()
                     .HasForeignKey("USERID")
                     .HasPrincipalKey(u => u.UserId);
        }
    }
}
