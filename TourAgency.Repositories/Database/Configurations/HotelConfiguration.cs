using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class HotelConfiguration : IEntityTypeConfiguration<Hotel>
    {
        public void Configure(EntityTypeBuilder<Hotel> builder)
        {
            builder.Property(h => h.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(h => h.Name).IsUnique();
            builder.Property(h => h.Star)
                .IsRequired();

            builder.ToTable(t => 
                t.HasCheckConstraint(
                    "CK_Hotels_Star",
                    "[Star] BETWEEN 1 AND 5"
                ));

            builder.Property(h => h.PricePerNight)
                .HasColumnType("decimal(18,2)");
            builder.HasOne(h => h.City)
                .WithMany(c => c.Hotels)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(h => h.Services)
                .WithMany(s => s.Hotels)
                .UsingEntity("HotelServiceLinks");
            builder.ConfigureSystemColumns(h => h.SystemColumns);
        }
    }
}
