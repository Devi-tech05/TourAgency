using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TourAgency.Entities;

namespace TourAgency.Repositories.Database.Configurations
{
    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(30);
            builder.HasIndex(c => c.Name).IsUnique();
            builder.HasOne(c => c.Country)
                .WithMany(c => c.Cities)
                .HasForeignKey(c => c.Country.Id)
                .OnDelete(DeleteBehavior.Cascade);
            builder.ConfigureSystemColumns(c => c.SystemColumns);
        }
    }
}
