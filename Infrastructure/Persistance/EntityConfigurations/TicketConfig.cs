
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations
{
    public class TicketConfig : IEntityTypeConfiguration<Ticket>
    {
        public void Configure(EntityTypeBuilder<Ticket> builder)
        {
            builder.HasKey(t=> t.TicketId);
            builder.ToTable("TICKET");
            builder.Property(t => t.TicketType)
                .HasColumnName("TICKETTYPE");
            builder.Property(t => t.TicketId)
                .HasColumnName("ID");

        }
    }
}
