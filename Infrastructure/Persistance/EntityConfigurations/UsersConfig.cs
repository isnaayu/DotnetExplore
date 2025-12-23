
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistance.EntityConfigurations
{
    public class UsersConfig : IEntityTypeConfiguration<Users>
    {
        public void Configure(EntityTypeBuilder<Users> builder)
        {
            builder.HasKey(u => u.UserId);
            builder.ToTable("USERS");
            builder.Property(u => u.UserId)
                .HasColumnName("ID");
            builder.Property(u => u.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("USERNAME");

        }
    }
}
