using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasIndex(u => u.Username).IsUnique();

            builder.Property(u => u.Username)
                .HasMaxLength(30);

            builder.Property(u => u.PasswordHash)
                .HasColumnType("binary(64)");

            builder.ConfigureSystemColumns(u => u.SystemColumns);
        }
    }
}
